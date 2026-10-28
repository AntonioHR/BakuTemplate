using System.Collections.Generic;
using System.Linq;
using Plugins.Navigation2D;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls
{
    public partial class FlockingSeeker2D
    {

        public class IntervalFlockingFollowState : FollowStateBase
        {
            private DashingFlockingFollow asset;
            private List<FlockingSeeker2D.IntervalDash> dashes;
            private Timer cornersCheckCooldown;
            private bool foundCorners;
            private Vector2 velocity;
            private bool controlledByAgent;
            private const float DefaultCornerCheckCoolDown = .2f;

            public override Vector2 Velocity => controlledByAgent ? base.Velocity : velocity;

            public IntervalFlockingFollowState(DashingFlockingFollow asset)
            {
                this.asset = asset;
            }

            protected override void Begin()
            {
                base.Begin();
                Context._navMeshAgent.stoppingDistance = asset.directFollowRange;
                dashes = new List<FlockingSeeker2D.IntervalDash>();
                dashes.Add(asset.oscillationDash.Build(Context));
                dashes.Add(asset.positionDash.Build(Context));
                cornersCheckCooldown = Timer.CreateWithCountdown(DefaultCornerCheckCoolDown + Random.Range(-.05f, .05f));

                foreach (var dash in dashes)
                {
                    dash.Reset();
                }
            }


            public override void Update()
            {

                Context.LookDirection = -Context.FromTarget;

                Context.ApplyWind();
                PushFromFlock();
                CheckForCorners();

                bool inFollowRange = Context.ToTarget.magnitude >= asset.directFollowRange;
                bool hasWind = Context.windEnabled && Context.windChecker.InTouch.Any();

                controlledByAgent = foundCorners || inFollowRange || hasWind;

                if(!controlledByAgent)
                {
                    //Reset velocity if we're going to dash
                    Context._navMeshAgent.velocity = Vector2.zero;
                    Context._navMeshAgent.isStopped = true;
                    Context._navMeshAgent.ResetPath();

                    velocity = Vector2.zero;
                    foreach (var dash in dashes)
                    {
                        velocity += dash.UpdateVelocity();
                    }

                    velocity += GetPullAway();

                    Context._navMeshAgent.Move(velocity * Time.deltaTime);
                } else
                {
                    Context._navMeshAgent.isStopped = false;
                    Context._navMeshAgent.SetDestination(GetArenaInfluencedMovementTarget());
                    foreach (var dash in dashes)
                    {
                        dash.Reset();
                    }
                }


            }


            private void CheckForCorners()
            {
                if (cornersCheckCooldown.CountdownOver)
                {
                    foundCorners = false;
                    NavMeshPath2D p = new NavMeshPath2D();
                    if (Context._navMeshAgent.CalculatePath(Context.Target.position, p))
                    {
                        DrawDebugPath(p);
                        if (p.corners.Length > 3)
                        {
                            foundCorners = true;
                        }
                    }
                    cornersCheckCooldown.StartCountdown(DefaultCornerCheckCoolDown);
                }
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

            private void PushFromFlock()
            {
                foreach (var seeker in Context.pushArea.InTouch)
                {
                    Vector2 pushFromThem = Context.transform.position - seeker.transform.position;
                    if (pushFromThem.sqrMagnitude == 0)
                        pushFromThem = Random.insideUnitCircle;
                    // float pow = Mathf.InverseLerp(0, Context.maxPushPen, pushFromThem.magnitude);
                    pushFromThem.Normalize();
                    if (pushFromThem.sqrMagnitude == 0)
                        pushFromThem = Vector2.left;

                    Context._navMeshAgent.velocity += pushFromThem * asset.pushForce * Time.deltaTime;
                }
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

            public override void OnDrawGizmos()
            {
                Vector3 pos = Context.transform.position;
                Gizmos.color = Color.red;
                Gizmos.DrawWireSphere(pos, asset.directFollowRange);
                Gizmos.color = Color.green;
                Gizmos.DrawWireSphere(pos, asset.positionDash.targetRangeMax);
                Gizmos.DrawWireSphere(pos, asset.positionDash.targetRangeMin);

                Vector3 targetPos = Context.Target.position;
                Quaternion rot = Quaternion.AngleAxis(asset.positionDash.targetAngleMax, Vector3.forward);
                Vector3 delta = Vector3.right * asset.positionDash.targetRangeMax;
                Gizmos.DrawLine(targetPos, targetPos + Quaternion.Inverse(rot) * delta);
                Gizmos.DrawLine(targetPos, targetPos + rot * delta);
                Gizmos.DrawLine(targetPos, targetPos + Quaternion.Inverse(rot) * -delta);
                Gizmos.DrawLine(targetPos, targetPos + rot * -delta);
            }
        }
    }
}

