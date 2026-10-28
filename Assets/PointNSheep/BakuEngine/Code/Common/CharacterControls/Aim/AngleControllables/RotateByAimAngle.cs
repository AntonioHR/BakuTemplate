using PointNSheep.BakuEngine.Utils;
using TriInspector;
using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls {
    public class RotateByAimAngle : AngleControllableBehaviour {
        public float offset;
        public bool roundToSteps;
        [ShowIf(nameof(roundToSteps))]
        public int steps = 32;
        public override void SetAngle(float value) {
            float target = value - offset;
            if (roundToSteps) {
                float step = 360 / (float)steps;
                int stepsCount = Mathf.RoundToInt(target / step);
                target = stepsCount * step;
            }
            transform.rotation = Quaternion.AngleAxis(target, Vector3.forward);
        }
    }
}
