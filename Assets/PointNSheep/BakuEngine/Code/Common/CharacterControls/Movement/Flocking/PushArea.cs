using PointNSheep.BakuEngine.Interactables;
using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls
{
    [RequireComponent(typeof(Collider2D))]
    public class PushArea : ObjectCheck<FlockingSeeker2D>
    {
        public override void OnAwake()
        {
        }

        protected override void OnTriggered(FlockingSeeker2D hitter)
        {
        }
    }
}
