
using System;
using PointNSheep.BakuEngine.BakuActions;
using PointNSheep.BakuEngine.CharacterControls;
using PointNSheep.BakuEngine.Combat.CombatStats;
using PointNSheep.BakuEngine.Combat.Hittables;
using PointNSheep.BakuEngine.Debugging;
using PointNSheep.BakuEngine.IdTriggers;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using UnityEngine;

namespace PointNSheep.BakuEngine.Combat.Units {
    public class CombatUnit : MonoBehaviour {
        public event Action<CombatUnit> IsFreeChanged;
        public event Action<CombatUnit> Dead;
        public event Action<CombatUnit> CleanedUp;
        
        #region Serialized Fields
        [Header("Components (required)")]
        public BakuActionsRunner actionRunner;
        public Health health;
        public Hittable hitbox;
        public FlockingSeeker2D seeker;
        public Animator animator;
        public IdTriggerContext triggerContext;
        [Header("Unit Configs")]
        [SerializeReference]
        public IBehaviour<CombatUnit>[] behaviours;
        public BakuActionPresetAsset spawnAction;
        public BakuActionPresetAsset deathAction;
        public string[] tags;
        public float knockbackSpeed = 10;
        #endregion

        private Observable<bool> _isFreeVar;
        private readonly UnitStateMachine _stateMachine = new UnitStateMachine();
        private Timer _aliveTimer;
        
        public IAgent Agent { get; private set; }
        public Vector3 SpawnPos { get; private set; }
        public bool PreSpawned { get; private set; } = true;
        public bool IsFree => _isFreeVar.Value;
        public float TimeAlive => _aliveTimer.ElapsedSeconds;

        #region Event Functions

        private void Awake() {
            _isFreeVar = new Observable<bool>(false, OnFreeChanged);
            health.Died += OnDeadByHealth;
            behaviours.InitBehaviours(this);
            Agent = GetComponent<IAgent>();
            if (Agent == null)
            {
                PnSDebugging.LogWarning($"No agent component found on {gameObject.name}. Adding a null agent.", this, category:nameof(CombatUnit), color:Color.orangeRed);
                Agent = gameObject.AddComponent<UnitNullAgent>();
            }
        }
        private void Start() {
            if (_aliveTimer == null)
                OnSpawned(preSpawned: true);
            
            SpawnPos = transform.position;
            _stateMachine.Begin(this);
        }
        private void Update() {
            _stateMachine.CurrentState.Update();
        }

        #endregion
        
        
        public void OnSpawned() => OnSpawned(false);
        
        public void OnSpawned(bool preSpawned) {
            PreSpawned = preSpawned;
            // BlackboardVariable<GameObject> target;
            // agent.BlackboardReference.GetVariable("target", out target);
            _aliveTimer = Timer.CreateAndStart();
            gameObject.SetActive(true);
        }
        
        public void Cleanup() {
            CleanedUp?.Invoke(this);
            Destroy(gameObject);
        }
        public void SetFree(bool value) {
            _isFreeVar.Value = value;
        }

        private void OnFreeChanged(bool _, bool __) {
            IsFreeChanged?.Invoke(this);
        }
        private void OnDeadByHealth(Health _) {
            _stateMachine.CurrentState.OnDead();
        }
        public void FireDeathTriggers() {
            Dead?.Invoke(this);
        }
        public void DoKnockback(Vector2 direction, float distance, float totalStagger) {
            _stateMachine.CurrentState.DoKnockback(direction, distance, totalStagger);
        }
        public void PerformAction(IBakuActionPreset performedAction, Action<bool> callback) {
            _stateMachine.CurrentState.PerformAction(performedAction, callback);
        }

        [Serializable]
        public class BasicAnimationTriggers : IBehaviour<CombatUnit> {
            public string idleId = "Idle";
            public string deadId = "Dead";
            public void Init(CombatUnit target) {
                target.actionRunner.ActionFinished += ()=> OnActionFinished(target);
                target.health.Died += (_) => OnDied(target);
            }

            private void OnDied(CombatUnit target)
            {
                if(!string.IsNullOrEmpty(deadId))
                    target.animator.Play(deadId);
            }

            private void OnActionFinished(CombatUnit target) {
                if(!string.IsNullOrEmpty(idleId))
                    target.animator.Play(idleId);
            }
        }
    }
}
