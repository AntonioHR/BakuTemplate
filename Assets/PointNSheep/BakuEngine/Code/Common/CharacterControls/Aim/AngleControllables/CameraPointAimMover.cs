using System;
using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls {
    public class CameraPointAimMover : MonoBehaviour {
        public float deadZone = 1;
        public float maxZone = 5;

        public float maxOffset = 3;
        public AnimationCurve curve;
        private IAimInputSource _aim;
        private Vector2 dampVel;
        private float smoothTime = .2f;
        private void Awake() {
            _aim = GetComponentInParent<IAimInputSource>();
        }
        private void Update() {
            Vector2 offset = GetOffset();
            transform.localPosition = Vector2.SmoothDamp(transform.localPosition, offset, ref dampVel, smoothTime);
        }
        // private void OnDisable() {
        //     transform.localPosition = Vector2.zero;
        // }
        private Vector2 GetOffset() {

            Vector2 result;
            Vector2 aimVec = _aim.AimVector;

            float mag = aimVec.magnitude;
            aimVec.Normalize();

            float distance = GetOffsetLength(mag);
            result = aimVec * distance;
            return result;
        }
        private float GetOffsetLength(float aimDistance) {
            if (aimDistance < deadZone)
                return 0;
            else {
                float t = Mathf.InverseLerp(deadZone, maxZone, aimDistance);
                return curve.Evaluate(t) * maxOffset;
            }
        }
    }
}
