using System;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using UnityEngine;
using UnityEngine.Serialization;

namespace PointNSheep.BakuEngine.CharacterControls {
    public class ToggleFlipByAim : AngleControllableBehaviour {
        public enum Mode
        {
            Horizontal,
            Vertical
        }

        public Mode mode;
        public bool invert;
        [SerializeReference]
        public IToggle[] flipped;
        [SerializeReference]
        public IToggle[] notFlipped;

        public GameObject[] flippedObjects;
        public GameObject[] notFlippedObjects;

        private Observable<bool> isFlipped;

        private void Awake()
        {
            isFlipped = new Observable<bool>(false, FlipChanged);
            FlipChanged(true, false);
        }

        public bool Locked { get; set; }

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
            foreach (var t in flipped)
            {
                t.SetOn(flip);
            }foreach (var t in notFlipped)
            {
                t.SetOn(!flip);
            }
            foreach (var o in flippedObjects)
            {
                o.SetActive(flip);
            }
            foreach (var o in notFlippedObjects)
            {
                o.SetActive(!flip);
            }
        }

    }
}
