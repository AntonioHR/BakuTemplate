using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls
{
    public partial class FlockingSeeker2D
    {

        public abstract class FollowStateBase : FlockingSeeker2D.State
        {
            public override void OnTargetChanged()
            {
                if (Context.Target == null)
                    ExitTo(new FlockingSeeker2D.NoTargetState());
            }
            protected override void Begin()
            {
                if (Context.Target == null)
                    ExitTo(new FlockingSeeker2D.NoTargetState());
            }
            
            protected Vector2 GetArenaInfluencedMovementTarget()
            {
                if (Context.IsInUndesiredArea())
                {
                    var arena = Context.Arena;
                    Debug.Assert(arena.DesiredArea != null, "Arena needs a desired area");
                    return arena.DesiredArea.Collider.ClosestPoint(Context.transform.position);
                }
                else
                {
                    Vector2 basePos =Context.Target.position;
                    var windVec = -Context.GetWindVector();
                    return basePos + windVec * FlockingSeeker2D.WindCorrection;
                }
            }
        }
    }
}
