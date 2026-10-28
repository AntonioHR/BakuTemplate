using System;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using UnityEngine.UI;

namespace BakuEngine.Vfx {
    public class UIImageGradientAnimation : MonoBehaviour {
        public Image target;
        public Gradient gradient;
        public float period;
        public enum Mode{ Loop, PingPong }
        public Mode mode;
        private Timer timer;

        private void OnEnable() {
            target.color = gradient.Evaluate(0);
            timer = Timer.CreateAndStart();
        }
        private void OnDisable() {
            target.color = gradient.Evaluate(0);
        }
        public void Update() {
            target.color = gradient.Evaluate(GetT());
        }
        private float GetT() {

            switch (mode) {

                case Mode.Loop:
                    return (timer.ElapsedSeconds / period) % 1;
                case Mode.PingPong:
                    float t = timer.ElapsedSeconds / period % 2;
                    return t <= 1 ? t : (2 - t);
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

    }
}
