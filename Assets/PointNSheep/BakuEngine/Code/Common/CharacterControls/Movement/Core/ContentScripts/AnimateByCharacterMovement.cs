using System;
using System.Linq;
using PointNSheep.BakuEngine.FloatingMessage;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls.Core
{
    [RequireComponent(typeof(IMovingChar))]
    [RequireComponent(typeof(Animator))]
    public class AnimateByCharacterMovement : MonoBehaviour {
        IMovingChar _char;
        Animator _animator;
        private Observable<bool> _flipVar;
        public SpriteRenderer mainSpriteOverride;
        public SpriteRenderer[] extraSprites;
        public bool fixateDirection;
        public bool invertFlip;
        public enum Mode { TwoDirections, FourDirections }
        public Mode directionMode;
        [SerializeReference]
        public IBehaviour[] behaviours;
        private SpriteRenderer _spr;
        private float _prevFlipInput;
        private bool _hasChangeDirectionParam;
        private IFlippable[] _flipBehaviours;
        private static readonly int AnimParamVelocityMagnitude = Animator.StringToHash("velocity_magnitude");
        private static readonly int AnimParamChangedDirection = Animator.StringToHash("changed_direction");
        private static readonly int AnimParamSpriteDirection = Animator.StringToHash("sprite_direction");

        private SpriteRenderer RefSprite => _spr == null? extraSprites[0] : _spr;
        public bool IsFlipped => _flipVar.Value;
        private void Start()
        {
            _char = GetComponent<IMovingChar>();
            _animator = GetComponent<Animator>();
            FindFlippableObjects();

            _hasChangeDirectionParam = _animator.parameters.Any(p => p.nameHash == AnimParamChangedDirection);

            if(RefSprite != null)
                OnFlip(RefSprite.flipX);
        }

        private void FindFlippableObjects()
        {
            _flipBehaviours = GetComponents<IFlippable>();
            _spr = mainSpriteOverride != null ? mainSpriteOverride : GetComponentInChildren<SpriteRenderer>();
        }



        private void Update()
        {
            if(!fixateDirection)
                UpdateDirection();

            _animator.SetFloat(AnimParamVelocityMagnitude, _char.GetSpeed());

        }

        private void UpdateDirection() {

            switch (directionMode) {

                case Mode.TwoDirections:
                    UpdateFlip(_char.LookVector.x);
                    break;
                case Mode.FourDirections:
                    var direction = TopDown.CalculateSpriteDir(_char.LookVector, out float flipInput);
                    UpdateDirection(direction);
                    UpdateFlip(flipInput);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
        private void UpdateDirection(TopDown.SpriteDirection? direction) {
            if (direction.HasValue) {
                _animator.SetFloat(AnimParamSpriteDirection, (int)direction.Value);
                
                foreach (var b in behaviours) {
                    b.DirectionUpdate(direction.Value);
                }
            }
        }


        private void UpdateFlip(float flipInput) {
            if(flipInput * _prevFlipInput < 0 || (_prevFlipInput == 0 && flipInput != 0))
            {
                bool flip = invertFlip ? flipInput < 0 : flipInput > 0;
                if (_flipVar.SetValue(flip)) {
                    OnFlip(flip);
                }
            }
            _prevFlipInput = flipInput;
        }

        private void OnFlip(bool flip)
        {
            if (_spr != null)
                _spr.flipX = flip;
            foreach (var sr in extraSprites)
            {
                sr.flipX = flip;
            }
            
            foreach (var b in behaviours) {
                b.OnFlipUpdate(flip);
            }
            foreach (var b in _flipBehaviours) {
                b.OnFlipUpdate(flip);
            }
            if(Application.isPlaying && _hasChangeDirectionParam)
                _animator.SetTrigger(AnimParamChangedDirection);
        }
        [Button("Flip Direction")]
        public void _ToggleFlipInEditor() {
            RuntimeEditorUtils.SafeSaveUndo(this, "Sprite Flip");
            FindFlippableObjects();
            OnFlip(!RefSprite.flipX);
        }
        public interface IBehaviour {
            void OnFlipUpdate(bool flip);
            void DirectionUpdate(TopDown.SpriteDirection dir);
        }

        [Serializable]
        public class PropagateFlip : IBehaviour {
            public bool invert;
            public SpriteRenderer target;
            public void OnFlipUpdate(bool flip) {
                target.flipX = flip ^ invert;
            }
            public void DirectionUpdate(TopDown.SpriteDirection dir) {
            }
        }
        
        [Serializable]
        public class PropagateDirection : IBehaviour {
            public Animator animator;
            
            public void OnFlipUpdate(bool flip) {
            }
            public void DirectionUpdate(TopDown.SpriteDirection dir) {
                if(Application.isPlaying)
                    animator.SetFloat(AnimParamSpriteDirection, (int)dir);
            }
        }
        
        
        [Serializable]
        public class FlipPositionHorizontal : IBehaviour {
            public float xOffset = 1;
            public Transform target;
            
            public void OnFlipUpdate(bool flip) {
                target.localPosition = target.localPosition.WithX(flip ? -xOffset : xOffset);
            }
            public void DirectionUpdate(TopDown.SpriteDirection dir) {
            }
        }
        
        [Serializable]
        public class FlipScale : IBehaviour {
            public Transform[] targets;
            
            public void OnFlipUpdate(bool flip) {
                foreach (var t in targets) {
                    float scale = Mathf.Abs(t.localScale.x);
                    t.localScale = t.localScale.WithX(flip ? -scale : scale);
                }
            }
            public void DirectionUpdate(TopDown.SpriteDirection dir) {
                
                foreach (var t in targets) {
                    float yScale = Mathf.Abs(t.localScale.y);
                    switch (dir) {
                        case TopDown.SpriteDirection.Side:
                            break;
                        case TopDown.SpriteDirection.North:
                            t.localScale = t.localScale.WithY(yScale);
                            break;
                        case TopDown.SpriteDirection.South:
                            t.localScale = t.localScale.WithY(-yScale);
                            break;
                        default:
                            throw new ArgumentOutOfRangeException(nameof(dir), dir, null);
                    }
                }
            }
        }
    }
}