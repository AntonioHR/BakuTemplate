using PointNSheep.BakuEngine.CharacterControls;
using PointNSheep.BakuEngine.CharacterControls.Core;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.Combat.Units {
    [RequireComponent(typeof(IMovingChar))]
    [RequireComponent(typeof(Animator))]
    public class UnitAnimator : MonoBehaviour {
        public SpriteRenderer sr;
        public Animator animator;
        private IMovingChar seeker;
        private static readonly int AnimParamVelocityMagnitude = Animator.StringToHash("velocity_magnitude");
        private static readonly int AnimParamSpriteDirection = Animator.StringToHash("sprite_direction");
        
        
        private void Start() {
            seeker = GetComponent<IMovingChar>();
        }
        private void Update() {
            var lookDir = seeker.LookVector;

            if (!Mathf.Approximately(lookDir.y, 0)) {
                TopDown.SpriteDirection dir = lookDir.y > 0 ? TopDown.SpriteDirection.North : TopDown.SpriteDirection.South;
                animator.SetFloat(AnimParamSpriteDirection, (int)dir);
            }

            if(!Mathf.Approximately(lookDir.x, 0))
                sr.flipX = lookDir.x < 0;
            
            
            animator.SetFloat(AnimParamVelocityMagnitude, seeker.Velocity.magnitude);
        }
    }
}
