using System;
using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.Combat.Units;
using PointNSheep.BakuEngine.IdSets;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using UnityEngine;
using UnityEngine.Serialization;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;
using SysRandom = System.Random;

namespace PointNSheep.BakuEngine.Combat.Encounters {
    [Serializable]
    public class EncounterSpawn {

        public SpawnMode spawnMode;
        [ShowIf(nameof(spawnMode), SpawnMode.Custom)]
        [SerializeReference]
        public ISpawnMode customSpawnMode;
        public enum SpawnPointMode {Any, RequireTagless, RequireTag }
        public SpawnPointMode spawnPointMode = SpawnPointMode.Any;
        [FormerlySerializedAs("spawnPointGroupId"),ShowIf(nameof(spawnPointMode), SpawnPointMode.RequireTag)]
        [SerializeField] private string _spawnPointGroupId;
        [ListDrawerSettings(Draggable = true, AlwaysExpanded = true)]
        public SpawnEl[] enemies;

        public enum SpawnMode {
            Grouped,
            Spread,
            Custom
        }
        

        public IEnumerable<CombatUnit> SpawnUnits(EncounterSpawnContext ctxt) {
            var result = new List<CombatUnit>();
            
            string[] allEnemies = enemies.SelectMany(e=>Enumerable.Repeat(e.id, e.amount)).ToArray();
            Vector3[] spawns = GenerateSpawns(ctxt, allEnemies.Length);
            Debug.Assert(allEnemies.Length == spawns.Length);

            var enemySet = ctxt.enemySet;
            for (int i = 0; i < spawns.Length; i++) {
                CombatUnit instance;
                var prefab = enemySet.units[allEnemies[i]];
                var pos = spawns[i];
                if (ctxt.spawnDisabled) {
                    instance = prefab.InstantiateDisabled(ctxt.encounter.SpawnedContainer, pos, Quaternion.identity);
                } else {
                    instance = Object.Instantiate(prefab, pos, Quaternion.identity, ctxt.encounter.SpawnedContainer);
                    instance.OnSpawned();
                }
                result.Add(instance);
                
            }
            return result;
        }
        private Vector3[] GenerateSpawns(EncounterSpawnContext ctxt, int amount) {
            switch (spawnMode) {
                case SpawnMode.Grouped:
                    return new GroupSpawn().GenerateSpawns(ctxt, this, amount);
                case SpawnMode.Spread:
                    return new SpreadSpawn().GenerateSpawns(ctxt, this, amount);
                case SpawnMode.Custom:
                    return customSpawnMode.GenerateSpawns(ctxt, this, amount);
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
        private IReadOnlyList<SpawnPoint> GetSpawnOptions(Encounter encounter) {
            switch (spawnPointMode) {

                case SpawnPointMode.Any:
                    return encounter.GetAllSpawnPoints();
                case SpawnPointMode.RequireTagless:
                    return encounter.GetTaglessSpawnPoints();
                case SpawnPointMode.RequireTag:
                    return encounter.GetSpawnPointsWithTag(_spawnPointGroupId);
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
        [Serializable]
        public class SpawnEl {
            [FromIdSet("enemy")]
            public string id;
            [Min(1)]
            public int amount = 1;
        }
        
        public interface ISpawnMode {
            Vector3[] GenerateSpawns(EncounterSpawnContext ctxt, EncounterSpawn spawn, int amount);
        }

        public class GroupSpawn : ISpawnMode {

            public Vector3[] GenerateSpawns(EncounterSpawnContext ctxt, EncounterSpawn spawn, int amount) {
                var spawnPoints = spawn.GetSpawnOptions(ctxt.encounter);
                if (spawnPoints.Count == 0) {
                    string groupId = spawn.spawnPointMode == SpawnPointMode.RequireTag ? spawn._spawnPointGroupId : String.Empty;
                    throw new Exception($"No Spawn Points options found that meet the criteria - {spawn.spawnPointMode} - Group ID: " +
                                        $"{groupId}");
                }

                var options = spawnPoints.Except(ctxt.spawnsUsedByGroups).ToList();
                if (!options.Any()) {
                    options = spawnPoints.ToList();
                    ctxt.spawnsUsedByGroups = ctxt.spawnsUsedByGroups.Except(spawnPoints).ToList();
                }
                var point = options.GetRandomItem();
                ctxt.spawnsUsedByGroups.Add(point);
                
                var result = new List<Vector3>();
                for (int i = 0; i < amount; i++) {
                    result.Add(point.GeneratePoint());
                }

                return result.ToArray();
            }
        }
        
        public class SpreadSpawn : ISpawnMode {

            public Vector3[] GenerateSpawns(EncounterSpawnContext ctxt, EncounterSpawn spawn, int amount) {
                var spawnPoints = spawn.GetSpawnOptions(ctxt.encounter);
                if (spawnPoints.Count == 0) {
                    string groupId = spawn.spawnPointMode == SpawnPointMode.RequireTag ? spawn._spawnPointGroupId : String.Empty;
                    throw new Exception($"No Spawn Points options found that meet the criteria - {spawn.spawnPointMode} - Group ID: " +
                                        $"{groupId}");
                }

                var tempResult = new List<Vector3>();
                int spawnPointsTotal = spawnPoints.Count;
                int remaining = amount;
                
                while (remaining > spawnPointsTotal) {
                    tempResult.AddRange(spawnPoints.Select(p=>p.GeneratePoint()));
                    remaining -= spawnPointsTotal;
                }

                if (remaining > 0) {
                    var randomizedRemainders = spawnPoints.OrderBy(s => Random.value).Take(remaining);
                    tempResult.AddRange(randomizedRemainders.Select(r=>r.GeneratePoint()));
                }
                
                var result = tempResult.ToArray();
                result.Shuffle();
                return result;
            }
        }
    }
}
