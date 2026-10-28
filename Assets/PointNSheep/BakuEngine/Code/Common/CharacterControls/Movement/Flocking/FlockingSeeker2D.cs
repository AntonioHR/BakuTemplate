using System;
using System.Linq;
using CleverCrow.Fluid.BTs.Tasks;
using Plugins.Navigation2D;
using PointNSheep.BakuEngine.CharacterControls.Core;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using UnityEngine;
using UnityEngine.Serialization;

namespace PointNSheep.BakuEngine.CharacterControls
{
    [DeclareBoxGroup("References")]
    [DeclareToggleGroup("Wind")]
    [DeclareToggleGroup("Keep Distance")]
    [RequireComponent(typeof(NavMeshAgent2D))]
    [RequireComponent(typeof(Rigidbody2D))]
    public partial class FlockingSeeker2D : MonoBehaviour, IMovingChar
    {

        public void AddStopRequest() {
            if (stopRequests.CountUp()) {
                stateMachine.CurrentState.RefreshFollowState();
            }
        }
        public void RemoveStopRequest() {
            if (stopRequests.CountDown()) {
                stateMachine.CurrentState.RefreshFollowState();
            }
        }
        public void StopFor(float seconds, Vector3? lookDirection = null, Action callback = null)
        {
            Debug.Log($"Stopped Looking at Direction {lookDirection}"); 
            stateMachine.CurrentState.StopRequested(seconds, lookDirection ?? LookDirection, callback);
        }
        public void PerformDash(Vector3 direction, float distance, float speed, Action callback = null, AnimationCurve positionCurve = null, bool isBackwards = false)
        {
            direction.z = 0;
            stateMachine.CurrentState.DashRequest(direction, distance, speed, positionCurve, isBackwards: isBackwards, callback: callback);
        }
        public void PerformDashByDistanceDuration(Vector3 direction, float distance, float  duration, Action callback = null, AnimationCurve positionCurve = null, bool isBackwards = false)
        {
            direction.z = 0;
            float speed = distance/duration;
            stateMachine.CurrentState.DashRequest(direction, distance, speed, positionCurve, callback, isBackwards);
        }

        public void SetMovementStyle(MovementStyle style)
        {
            selectedStyle = style;
            RefreshMovementStyle();
        }
        public void SetToApproachMode(float range)
        {
            _approachModeOn = true;
            _approachRange = range;
            RefreshMovementStyle();
        }
        public void StopApproachMode()
        {
            _approachModeOn = false;
            RefreshMovementStyle();
        }

        public void SetTarget(Vector3 targetPos)
        {
            Target = targetPos.ToFlockingTarget();
        }
        public void SetTarget(Transform targetTransform)
        {
            Target = targetTransform.ToFlockingTarget();
        }
        public void SetLookDirection(Vector2 direction)
        {
            LookDirection = direction;
        }

        public void SetToMaxVelocity(Vector2 direction)
        {
            _navMeshAgent.velocity = direction * _navMeshAgent.speed;
        }
        public IFlockingTarget Target
        {
            get => _target;
            set
            {
                if (value == _target)
                    return;

                _target = value;
                OnTargetChanged();
            }
        }
        public Vector2 Velocity => stateMachine?.CurrentState?.Velocity ?? Vector2.zero;

        public float RadialVelocity => Vector2.Dot(Velocity, ToTarget.normalized);

        public Vector2 LookDirection { get; private set; }
        public MovementStyle ActiveMovementStyle => movementStyle.Value;

        #region Unity Messages
        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody2D>();
            _navMeshAgent = GetComponent<NavMeshAgent2D>();
            angleControllableObjects = GetComponentsInChildren<IAngleControllable>();
            movementStyle = new Observable<MovementStyle>(null, OnStyleChange);
            stateMachine.Begin(this);
            RefreshMovementStyle();
        }



        private void OnStyleChange(MovementStyle previousValue, MovementStyle newValue)
        {
            previousValue?.OnDeactivate(this);
            newValue?.OnActivate(this);
            stateMachine.CurrentState.MovementStyleChanged();
        }

        private void OnEnable()
        {
            if(started)
                _navMeshAgent.Warp(transform.position);
        }
        private void Start()
        {
            _defaultSpeed = _navMeshAgent.speed;
            _defaultAccel = _navMeshAgent.acceleration;
            if (!_approachModeOn)
                _navMeshAgent.stoppingDistance = maxDistance;
            started = true;
            if (windChecker == null)
                windEnabled = false;
        }

        private void FixedUpdate()
        {
            stateMachine.CurrentState.FixedUpdate();
        }
        private void Update()
        {
            if (!updateFrameChecker.HasTriggeredThisFrame)
            {
                stateMachine.CurrentState.Update();
                updateFrameChecker.OnTriggered();
            }
            RefreshAngleObjects();
        }

        private void OnDrawGizmos()
        {
            //Gizmos.color = Color.magenta;
            //Gizmos.DrawWireSphere(transform.position, minDistance);
            //Gizmos.DrawWireSphere(transform.position, maxDistance);
            //Gizmos.color = Color.gray;
            //Gizmos.DrawWireSphere(transform.position, minDistance - maxPushPenetration);
            //if(_navMeshAgent!= null)
            //{
            //    Gizmos.color = Color.red;
            //    Gizmos.DrawWireSphere(transform.position, _navMeshAgent.stoppingDistance);
            //}

            stateMachine?.CurrentState?.OnDrawGizmos();
        }
        #endregion



        private Vector2 FromTarget => Target == null ? Vector2.zero : (Vector2)(transform.position - Target.position);
        private Vector2 ToTarget => -FromTarget;
        private void OnTargetChanged() {
            _timeOnCurrentTarget.Restart();
            stateMachine.CurrentState.OnTargetChanged();
        }

        public void DoDialogueMoveTo(Vector3 target, float? speed, bool flip, Action<bool> callback)
        {
            stateMachine.CurrentState.DoDialogueMoveTo(target, speed, flip, callback);
        }


        private void RefreshAngleObjects()
        {
            float angle = LookDirection.ToAngle();
            
            foreach (var angleControllable in angleControllableObjects) {
                angleControllable.SetAngle(angle);   
            }
        }
        private void RefreshMovementStyle()
        {
            movementStyle.Value = (_approachModeOn ? approachStyle : selectedStyle) ?? defaultMovementStyle;
        }
        public void ResetSpeedAndAccelOverride()
        {
            _navMeshAgent.speed = _defaultSpeed;
            _navMeshAgent.acceleration = _defaultAccel;
        }
        public void SetSpeedOverride(float speed)
        {
            Debug.Assert(started);
            _navMeshAgent.speed = speed;
        }
        public void SetSpeedAndAccelOverrideByMultiplier(float? mutltiplier)
        {
            Debug.Assert(started);
            _navMeshAgent.speed = (mutltiplier ?? 1) * _defaultSpeed;
            _navMeshAgent.acceleration = (mutltiplier ?? 1) * _defaultAccel;
        }

        public void WarpTo(Vector2 position)
        {
            _navMeshAgent.Warp(position);
        }

        public bool IsInAreaOfType(ArenaArea.AreaType type) => arenaAreaChecker != null && arenaAreaChecker.InTouch.Any(t => t.type == type);
        

        public bool IsInUndesiredArea()
        {
            bool avoid = IsInAreaOfType(ArenaArea.AreaType.AvoidArea);
            bool required = IsMissingRequiredArea();
            return avoid || required;
        }
        public void TriggerEarlyUpdate()
        {
            Update();
        }

        private bool IsMissingRequiredArea() {
            if (arenaAreaChecker == null)
                return false;
            
            var requiredArea = Arena?.RequiredArea;
            if (Equals(requiredArea, null)) return false;

            return !this.IsInAreaOfType(ArenaArea.AreaType.RequiredArea);

        }


        public Vector2 GetWindVector() {
            if (!windEnabled)
                return Vector2.zero;
            else {
                return windChecker.GetWindVector();
            }
        }


        #region Unity Fields
        
        [GroupNext("References")]
        [Required]
        [SerializeField] private PushArea pushArea;
        [SerializeField] private MovementStyle approachStyle;
        [SerializeField] private MovementStyle defaultMovementStyle;
        [Header("Optional")]
        [SerializeField] private ArenaAreaChecker arenaAreaChecker;
        [UnGroupNext]

        [GroupNext("Keep Distance")]
        [SerializeField] private bool keepDistanceEnabled = true;
        [Header("Keep Distance Range")]
        [SerializeField] private float minDistance = 3;
        [SerializeField] private float maxDistance = 4;
        [Header("Keep Distance Strength")]
        [SerializeField] private float pushFromTarget = 2;
        [SerializeField] private float minForceScale = .5f;
        [SerializeField] private float maxPushPenetration = 2;
        [SerializeField] private float pushAwaySpeedCap = 4;
        [UnGroupNext]
        [Group("Wind")]
        [SerializeField] private bool windEnabled;
        [Group("Wind")]
        [SerializeField] private WindAreaChecker windChecker;
        #endregion

        #region Behaviour Tree Agent Methods
        public TaskStatus WaitReachedTarget()
        {
            Debug.DrawLine(transform.position, Target.position, Color.darkGreen);
            //Set as failure if no target found
            var distance = Vector3.Distance(Target.position, transform.position);

            if (distance < .05f) {
                return TaskStatus.Success;
            }

            if (_timeOnCurrentTarget.ElapsedSeconds > .5f && !_navMeshAgent.hasPath && _navMeshAgent.remainingDistance > _navMeshAgent.stoppingDistance + .1f) {
                Debug.Log($"Agent has path == false, remaining Distance: {_navMeshAgent.remainingDistance}, {_navMeshAgent.isPathStale}");
                return TaskStatus.Failure;
            }
            
            return TaskStatus.Continue;
        }
        #endregion

        //State
        private MovementStyle selectedStyle;
        private Observable<MovementStyle> movementStyle;
        private FrameChecker updateFrameChecker;
        private Count stopRequests;
        private IAngleControllable[] angleControllableObjects;

        #region Readonly Inspector fields

        [ShowInInspector]
        private string CurrentStateName => stateMachine.StateName;
        #endregion

        #region Dependencies
        //From Components
        private Rigidbody2D _rigidbody;
        private IFlockingTarget _target;
        private NavMeshAgent2D _navMeshAgent;
        private readonly Timer _timeOnCurrentTarget = Timer.CreateWithInfiniteElapsed();
        private float _defaultSpeed;
        private float _defaultAccel;

        //Constructed
        private StateMachine stateMachine = new StateMachine();
        private bool _approachModeOn;
        private float _approachRange;
        private bool started;
        private const float WindCorrection = 1.5f;

        #endregion

        #region IMovingChar Implementation
        Rigidbody2D IMovingChar.Rigidbody => _rigidbody;
        Vector2 IMovingChar.LookVector => LookDirection;
        
        // ReSharper disable once Unity.NoNullPropagation
        private MovementArena Arena => arenaAreaChecker?.Arena;

        #endregion

        [Button, EnableInPlayMode, DisableInEditMode]
        private void DebugDrawPath()
        {
            var path = _navMeshAgent.path;
            var prev = path.corners.FirstOrDefault();
            foreach (var point in path.corners.Skip(1))
            {
                Debug.DrawLine(prev, point, Color.darkRed, 4);
            }
        }
    }

}
