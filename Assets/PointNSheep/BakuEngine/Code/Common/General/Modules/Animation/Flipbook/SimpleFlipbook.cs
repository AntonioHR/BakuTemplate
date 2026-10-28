using System;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls {
    [RequireComponent(typeof(SpriteRenderer))]
    public class SimpleFlipbookAnimation : MonoBehaviour {
        public FlipBookAnimation flipbook;
        public float framesPerSecond = 10;
        private Timer _timer;
        private SpriteRenderer _sr;

        private void Awake() {
            _timer = Timer.CreateAndStart();
            _sr = GetComponent<SpriteRenderer>();
        }
        private void Update() {
            RefreshAnimation();
        }
        private void RefreshAnimation() {
            _sr.Update(flipbook, _timer, framesPerSecond);
        }
    }

}
