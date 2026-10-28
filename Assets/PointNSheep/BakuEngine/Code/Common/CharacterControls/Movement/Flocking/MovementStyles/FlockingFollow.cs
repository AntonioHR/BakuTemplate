using UnityEngine;
using UnityEngine.Serialization;

namespace PointNSheep.BakuEngine.CharacterControls
{
    [CreateAssetMenu(menuName = "Common/Movement/Styles/Flocking Follow")]
    public class FlockingFollow : MovementStyle
    {

        [FormerlySerializedAs("push")]
        public float pushForce = 5;
        public float arrivedPushMultiplier = 2;
        [Header("Oscillation")]
        public float oscillationPauseMin = 1.25f;
        public float oscillationPauseMax = .75f;
        public float oscillationDuration = .3f;
        public float oscillationAngleRange = 45;


        public override FlockingSeeker2D.FollowStateBase GenerateState()
        {
            return new FlockingSeeker2D.FlockingFollowState(this);
        }

        public override void OnActivate(FlockingSeeker2D seeker)
        {
        }

        public override void OnDeactivate(FlockingSeeker2D seeker)
        {
        }
    }
}
