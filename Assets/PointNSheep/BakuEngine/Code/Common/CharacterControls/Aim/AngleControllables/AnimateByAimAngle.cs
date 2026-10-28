using System;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls {
    public class AnimateByAimAngle : AngleControllableBehaviour {
        public float aimRightAngle = 0;
        public Animator target;
        public bool flipSprite = false;
        [ShowIf(nameof(flipSprite))]
        public SpriteRenderer spriteRenderer;
        [ShowIf(nameof(flipSprite))]
        public bool invertFlip;
        private static readonly int AnimParamSpriteDirection = Animator.StringToHash("sprite_direction");
        public override void SetAngle(float value) {
            var dir = TopDown.CalculateSpriteDir(value + aimRightAngle, out float flip);

            if (flipSprite && !Mathf.Approximately(flip, 0))
                spriteRenderer.flipX = (flip > 0) ^ invertFlip;
            
            target.SetFloat(AnimParamSpriteDirection, (int)dir);
        }
    }
}
