using Plugins.Navigation2D;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls
{
    public partial class FlockingSeeker2D
    {

        public class FlockingFollowState : FollowStateBase
        {
            Vector2 oscillationDirection;
            private Timer oscilationTimer;
            private FlockingFollow asset;
            private Vector2 manualMove;
            private float _stoppingDistance;
            private const float DefaultCornerCheckCoolDown = .2f;

            public FlockingFollowState(FlockingFollow asset)
            {
                this.asset = asset;
            }

            protected override void Begin()
            {
                base.Begin();

                _stoppingDistance = Context._approachModeOn ? 0 : Mathf.Lerp(Context.minDistance, Context.maxDistance, Random.value);

                RefreshOscillation();
            }

            public override void Update()
            {
                Context._navMeshAgent.isStopped = false;
                Context._navMeshAgent.SetDestination(GetArenaInfluencedMovementTarget());
                Context._navMeshAgent.stoppingDistance = _stoppingDistance;
                manualMove = Vector2.zero;
                var path = Context._navMeshAgent.path.corners;
                if(path.Length > 0)
                    Debug.DrawLine(Context.transform.position, Context._navMeshAgent.path.corners[0], Color.red);
                
                Context.LookDirection = -Context.FromTarget;

                if (!Context._approachModeOn)
                {
                    PushFromFlock();
                    if (asset.oscillationDuration > 0 && oscilationTimer.CountdownOver)
                        ApplyOscillation();
                }

                Context.ApplyWind();

                manualMove += base.GetPullAway();

                Context._navMeshAgent.Move(manualMove);
            }
            private void DrawDebugPath(NavMeshPath2D p)
            {
                var prev = Context.transform.position;
                foreach (var c in p.corners)
                {
                    Debug.DrawLine(prev, c, Color.green, DefaultCornerCheckCoolDown);
                    prev = c;
                }
            }


            private void ApplyOscillation()
            {
                manualMove += oscillationDirection * (asset.pushForce * Time.deltaTime);

                if (oscilationTimer.ElapsedSeconds > asset.oscillationDuration)
                    RefreshOscillation();
            }

            private void RefreshOscillation()
            {
                oscilationTimer = Timer.CreateWithCountdown(Mathf.Lerp(asset.oscillationPauseMin, asset.oscillationPauseMax, Random.value));

                float angle = Random.Range(-asset.oscillationAngleRange, asset.oscillationAngleRange);
                if (Random.value > .5f)
                    angle += 180;
                Quaternion rot = Quaternion.AngleAxis(angle, Vector3.forward);
                oscillationDirection = rot * Context.ToTarget.Rot90().normalized;
            }

            private void PushFromFlock() {
                bool arrived = CheckArrived();
                float multiplier = arrived ? asset.arrivedPushMultiplier : 1;
                foreach (var seeker in Context.pushArea.InTouch)
                {
                    Vector2 pushFromThem = Context.transform.position - seeker.transform.position;
                    if (pushFromThem.sqrMagnitude == 0)
                        pushFromThem = Random.insideUnitCircle;
                    // float pow = Mathf.InverseLerp(0, Context.maxPushPen, pushFromThem.magnitude);
                    pushFromThem.Normalize();
                    if (pushFromThem.sqrMagnitude == 0)
                        pushFromThem = Vector2.left;

                    Debug.DrawLine(Context.transform.position, Context.transform.position + pushFromThem.To3D(0), arrived ? Color.orangeRed : Color.gray);
                    manualMove += pushFromThem * (asset.pushForce * multiplier * Time.deltaTime);
                }
            }
            private bool CheckArrived() {

                var distance = Vector2.Distance(Context.transform.position, Context._navMeshAgent.destination);
                bool arrived = distance < Context._navMeshAgent.stoppingDistance + .25f && Context._navMeshAgent.velocity.magnitude < .1f;
                return arrived;
            }

            public override void FixedUpdate()
            {
                
            }
            public override void OnTargetChanged()
            {
                if (Context.Target == null)
                    ExitTo(new FlockingSeeker2D.NoTargetState());
            }

            public override void MovementStyleChanged()
            {
                RefreshFollowState();
            }
        }

        private void ApplyWind()
        {
            if(windEnabled)
            {
                Vector2 windVec = GetWindVector();
                _navMeshAgent.Move(windVec * Time.deltaTime);
            }
        }
    }
}
