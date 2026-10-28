using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls
{
    public partial class FlockingSeeker2D
    {

        public class DirectToTargetState : FollowStateBase
        {
            private DirectToTarget directToTarget;

            public DirectToTargetState(DirectToTarget directToTarget)
            {
                this.directToTarget = directToTarget;
            }

            protected override void Begin()
            {
                if (Context.Target == null)
                    ExitTo(new FlockingSeeker2D.NoTargetState());

            }

            public override void Update()
            {

                if(Context.ToTarget.magnitude < Context._approachRange)
                {
                    Context._navMeshAgent.isStopped = false;
                    Context._navMeshAgent.stoppingDistance = 0;
                    Context._navMeshAgent.SetDestination((Vector2)Context.Target.position - Context.ToTarget.normalized * Context._approachRange);

                } else
                {
                    Context._navMeshAgent.isStopped = false;
                    Context._navMeshAgent.SetDestination(Context.Target.position);
                    Context._navMeshAgent.stoppingDistance = Context._approachRange;
                }

                Context.LookDirection = -Context.FromTarget;

            }
        }
    }
}