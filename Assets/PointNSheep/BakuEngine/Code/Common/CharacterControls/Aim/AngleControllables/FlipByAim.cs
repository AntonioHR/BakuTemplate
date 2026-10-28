using System;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls {
    public class FlipByAim : AngleControllableBehaviour {
        public enum Mode
        {
            Horizontal,
            Vertical
        }

        public Mode mode;
        public bool invert;

        private Observable<bool> isFlipped;

        private void Awake()
        {
            isFlipped = new Observable<bool>(false, FlipChanged);
        }

        public override void SetAngle(float value)
        {
            isFlipped.Value = GetFlip(value) ^ invert;
        }

        private bool GetFlip(float angle)
        {
            switch (mode)
            {
                case Mode.Horizontal:
                    return Mathf.Cos(angle * Mathf.Deg2Rad) >= 0;
                case Mode.Vertical:
                    return Mathf.Sin(angle * Mathf.Deg2Rad) >= 0;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }


        private void FlipChanged(bool _, bool flip)
        {
            switch (mode)
            {
                case Mode.Horizontal:
                    transform.localScale = transform.localScale.WithX(flip ? -1 : 1);
                    break;
                case Mode.Vertical:
                    transform.localScale = transform.localScale.WithY(flip ? -1 : 1);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

    }
}
