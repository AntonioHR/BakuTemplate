using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls
{
    [CreateAssetMenu(menuName ="Common/Movement/Styles/Direct To Target")]
    public class DirectToTarget : MovementStyle
    {
        public override FlockingSeeker2D.FollowStateBase GenerateState()
        {
            return new FlockingSeeker2D.DirectToTargetState(this);
        }

        public override void OnActivate(FlockingSeeker2D seeker)
        {
        }

        public override void OnDeactivate(FlockingSeeker2D seeker)
        {
        }
    }
}
