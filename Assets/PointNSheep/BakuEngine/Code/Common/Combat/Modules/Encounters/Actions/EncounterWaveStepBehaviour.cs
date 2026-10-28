using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.BakuActions;
using PointNSheep.BakuEngine.Combat.Units;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.Combat.Encounters
{
    public class EncounterWaveStepBehaviour : StepBehaviourInstanceBase
    {
        private Encounter encounter;
        private HashSet<CombatUnit> spawnedUnits = new HashSet<CombatUnit>();
        private readonly EncounterSpawn[] spawns;
        public override bool RequireContinue => spawnedUnits.Any();
        public EncounterWaveStepBehaviour(EncounterSpawn[] spawns)
        {
            this.spawns = spawns;
        }
        protected override void Init()
        {
            encounter = Owner.GetComponent<Encounter>();
        }
        public override void Begin()
        {
            SpawnAll();
        }
        private void SpawnAll()
        {
            var enemySet = encounter.GetSpawnSet();
            var context = new EncounterSpawnContext(encounter, this, enemySet);
            var spawnFx = encounter.spawnFx;
            bool useSpawnFx = spawnFx != null;
            context.spawnDisabled = useSpawnFx;
            foreach (var spawn in spawns)
            {
                var units = spawn.SpawnUnits(context);
                foreach (var unit in units)
                {
                    spawnedUnits.Add(unit);
                    if (useSpawnFx)
                    {
                        var matchingFx = FindMatchingFx(unit, spawnFx);
                        
                        if (matchingFx != null)
                            SpawnFxForUnit(matchingFx, unit);
                        else
                            Debug.LogWarning($"No matching FX found for unit with tags: {string.Join(", ", unit.tags)}");
                    }
                    unit.Dead += OnUnitDead;
                }
            }
        }
        private void OnUnitDead(CombatUnit obj)
        {
            spawnedUnits.Remove(obj);
        }

        private BakuFx FindMatchingFx(CombatUnit unit, List<BakuFx> fxList)
        {
            var unitTags = unit.tags.Select(t => t.ToLower()).ToHashSet();

            foreach (var fxPrefab in fxList)
            {
                if (!string.IsNullOrEmpty(fxPrefab.Tag) && unitTags.Contains(fxPrefab.Tag.ToLower()))
                    return fxPrefab;
            }

            return fxList.Count > 0 ? fxList[0] : null;
        }

        private void SpawnFxForUnit(BakuFx fxPrefab, CombatUnit unit)
        {
            var fxInstance = UnityEngine.Object.Instantiate( // retorna isso
                fxPrefab,
                unit.transform.position,
                fxPrefab.transform.rotation,
                encounter.SpawnedContainer
            );

            fxInstance.Finished += unit.OnSpawned; // faz isso no fluxo dentro do bloco if
        }
    }


    public class EncounterSpawnContext
    {
        public readonly Encounter encounter;
        public readonly SpawnSet enemySet;
        public readonly EncounterWaveStepBehaviour wave;
        public List<SpawnPoint> spawnsUsedByGroups = new();
        public bool spawnDisabled;
        public EncounterSpawnContext(Encounter encounter, EncounterWaveStepBehaviour wave, SpawnSet enemySet, bool spawnDisabled = false)
        {
            this.wave = wave;
            this.encounter = encounter;
            this.enemySet = enemySet;
            this.spawnDisabled = spawnDisabled;
        }
    }
}
