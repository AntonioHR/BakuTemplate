using PointNSheep.BakuEngine.Utils;
using TriInspector;
using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls.Core
{
    [RequireComponent(typeof(FlockingSeeker2D))]
    public class LookAtSeekerDirection : MonoBehaviour
    {
        public bool locked = false;
        private FlockingSeeker2D seeker;
        private Observable<bool> isFlipped;

        public enum FlipMode { ScaleRoot, SpriteList, ScaleList }
        public FlipMode flipMode;

        [ShowIf(nameof(flipMode), FlipMode.SpriteList)]
        public SpriteRenderer[] spritesToFlip;

        [ShowIf(nameof(flipMode), FlipMode.ScaleList)]
        public Transform[] transformsToFlip;

        public bool useFlipInvertTable;

        [ShowIf(nameof(useFlipInvertTable))]
        public bool[] flipInvert;

        private void Awake()
        {
            seeker = GetComponent<FlockingSeeker2D>();
            isFlipped = new Observable<bool>(CheckIsFlipped(), OnFlip);
        }

        private void Update()
        {
            if (!locked && seeker.LookDirection.x != 0)
                isFlipped.Value = seeker.LookDirection.x > 0;
        }

        private bool CheckIsFlipped()
        {
            switch (flipMode)
            {
                case FlipMode.ScaleRoot:
                    return transform.localScale.x < 0;

                case FlipMode.SpriteList:
                    foreach (var sprite in spritesToFlip)
                        if (sprite.flipX)
                            return true;

                    return false;

                case FlipMode.ScaleList:
                    foreach (var xform in transformsToFlip)
                        if (xform.localScale.x < 0)
                            return true;
                    
                    return false;

                default:
                    Debug.LogError("Impossible enum state: Failed to check if flipped");
                    return false;
            }
        }

        private void OnFlip(bool _, bool shouldFlip)
        {
            switch (flipMode)
            {
                case FlipMode.ScaleRoot:
                    {
                        float x = Mathf.Abs(transform.localScale.x) * (shouldFlip ? -1 : 1);
                        transform.localScale = transform.localScale.WithX(x);
                    }
                    break;

                case FlipMode.SpriteList:
                    for (int i = 0; i < spritesToFlip.Length; i++)
                    {
                        bool invert = useFlipInvertTable ? flipInvert[i] : false;
                        spritesToFlip[i].flipX = shouldFlip ^ invert;
                    }
                    break;
                
                case FlipMode.ScaleList:

                    for (int i = 0; i < transformsToFlip.Length; i++)
                    {
                        var xform = transformsToFlip[i];
                        bool invert = useFlipInvertTable ? flipInvert[i] : false;
                        float x = Mathf.Abs(xform.localScale.x) * ((shouldFlip ^ invert) ? -1 : 1);
                        xform.localScale = xform.localScale.WithX(x);
                    }
                    break;

                default:
                    Debug.LogError("Impossible enum state: Failed to flip object");
                    return;
            }
        }
    }
}