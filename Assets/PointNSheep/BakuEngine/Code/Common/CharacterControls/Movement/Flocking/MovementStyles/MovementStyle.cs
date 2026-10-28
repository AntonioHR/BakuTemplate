using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls
{
    public abstract class MovementStyle : ScriptableObject
    {
        public abstract FlockingSeeker2D.FollowStateBase GenerateState();

        public abstract void OnActivate(FlockingSeeker2D seeker);
        public abstract void OnDeactivate(FlockingSeeker2D seeker);
    }
}
