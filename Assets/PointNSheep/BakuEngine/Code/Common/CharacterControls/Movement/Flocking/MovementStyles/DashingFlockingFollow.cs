using UnityEngine;
using UnityEngine.Serialization;

namespace PointNSheep.BakuEngine.CharacterControls
{
    [CreateAssetMenu(menuName = "Common/Movement/Styles/Dashing Flocking Follow")]
    public class DashingFlockingFollow : MovementStyle
    {

        [FormerlySerializedAs("push")]
        public float pushForce = 5;
        public float directFollowRange =  6;
        //[Header("Player Distance")]
        //public float minDistance = 3;
        //public float maxDistance = 4;
        [Header("Push From Player")]
        public float minDistance = 3;
        public float pushFromTarget = 2;
        public float minForceScale = .5f;
        public float maxPushPenetration = 2;
        public float pushAwaySpeedCap = 4;
        //[Header("Oscillation")]
        //public float oscillationPauseMin = 1.25f;
        //public float oscillationPauseMax = .75f;
        //public float oscillationDuration = .3f;
        //public float oscillationAngleRange = 45;

        [Header("Target")]
        public FlockingSeeker2D.PositioningDash.Preset positionDash;
        public FlockingSeeker2D.OscillationDash.Preset oscillationDash;
        //public float minRange = 3;
        //public float maxRange = 5;
        //public float angle = 90;
        //[Header("Dashes")]
        //public float dashInterval = 1;
        //public float dashSpeed = 7;
        //public float dashDistance = 3;


        public override FlockingSeeker2D.FollowStateBase GenerateState()
        {
            return new FlockingSeeker2D.IntervalFlockingFollowState(this);
        }

        public override void OnActivate(FlockingSeeker2D seeker)
        {
        }

        public override void OnDeactivate(FlockingSeeker2D seeker)
        {
        }
    }
}
