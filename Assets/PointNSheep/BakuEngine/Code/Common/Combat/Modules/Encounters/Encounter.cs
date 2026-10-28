using System;
using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.BakuActions;
using PointNSheep.BakuEngine.IdSets;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using UnityEngine.Serialization;

namespace PointNSheep.BakuEngine.Combat.Encounters {
    [RequireComponent(typeof(BakuActionsRunner))]
    public class Encounter : MonoBehaviour, IMultiIdSetSource{
        #region Serialized Fields
        // public GenericDictionary<string, Transform> spawnPoints;

        [SerializeReference]
        public ISource<EncounterPreset> preset;

        [SerializeReference]
        public IBehaviour<Encounter>[] behaviours;
        public EncounterIdsSource idsSource;
        public List<BakuFx> spawnFx; // mudar pra dicionario
        #endregion


        private BakuActionsRunner actionRunner;
        private bool hasRun;
        // private Dictionary<string,List<SpawnPoint>> spawnPointsDict;
        private Dictionary<string,List<SpawnPoint>> spawnPointsByTag;
        private List<SpawnPoint> allSpawnPoints;
        private List<SpawnPoint> taglessSpawnPoints;

        // private List<SpawnPoint> defaultSpawnPoints;
        public Transform SpawnedContainer { get; private set; }
        public EncounterPreset ActiveEncounter { get; private set; }
        
        public BakuActionPresetAsset completionAction;
        
        
        public SpawnSet GetSpawnSet() {
            if (ActiveEncounter != null)
                return ActiveEncounter.idsSource.spawnSet;
            else
                return idsSource.spawnSet;
        }
        #region Event Functions

        private void Awake() {
            actionRunner = GetComponent<BakuActionsRunner>();
            InitializeSpawnPoints();

            SpawnedContainer = transform.AddChild("[SPAWNED]").transform;
            
            behaviours.InitBehaviours(this);
        }
        private void InitializeSpawnPoints() {

            var allSpawnPoints = GetComponentsInChildren<SpawnPoint>();
            this.allSpawnPoints = new List<SpawnPoint>(allSpawnPoints);
            var allTags = allSpawnPoints.SelectMany(s => s.tags).Distinct();
            taglessSpawnPoints = allSpawnPoints.Where(s => s.tags.Length == 0).ToList();
            spawnPointsByTag = allTags.ToDictionary(t => t, t => allSpawnPoints.Where(s => s.tags.Contains(t)).ToList());
        }

        #endregion
        public event Action Started;
        public event Action<bool> CombatEnded;
        public event Action<bool> CompletionFlowEnded;
        public void TryRun() {
            if(hasRun)
                return;
            
            hasRun = true;
            Started?.Invoke();
            ActiveEncounter = preset.GetTarget();
            actionRunner.Run(ActiveEncounter, EncounterFinished);
        }

        private void EncounterFinished(bool success) {
            CombatEnded?.Invoke(success);
            if (success && completionAction != null) {
                actionRunner.Run(completionAction.preset, OnPostCombatFlowFinished);
            } else {
                CompletionFlowEnded?.Invoke(false);
            }
        }
        private void OnPostCombatFlowFinished(bool success) {
            CompletionFlowEnded?.Invoke(success);
        }
        public void OnFailed() {
            actionRunner.Cancel();
        }

        [Serializable]
        public class OnEndTrigger : IBehaviour<Encounter> {
            [SerializeReference]
            public ITrigger[] triggers;
            public void Init(Encounter target) {
                target.CombatEnded += OnCombatEnded;
            }
            private void OnCombatEnded(bool obj) {
                foreach (var trigger in triggers) {
                    trigger.Fire();
                }
            }
        }

        public string[] GetIds(string setId) {
            if (ActiveEncounter != null)
                return ActiveEncounter.GetIds(setId);
            else {
                return idsSource.GetIds(setId);
            }
        }
        
        public IReadOnlyList<SpawnPoint> GetAllSpawnPoints() {
            return allSpawnPoints.AsReadOnly();
        }
        public IReadOnlyList<SpawnPoint> GetSpawnPointsWithTag(string id) {
            return spawnPointsByTag[id].AsReadOnly();
        }
        public IReadOnlyList<SpawnPoint> GetTaglessSpawnPoints() {
            return taglessSpawnPoints;
        }
    }

}
