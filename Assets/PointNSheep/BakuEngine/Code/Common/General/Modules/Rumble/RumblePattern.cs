using UnityEngine;

namespace PointNSheep.BakuEngine.Rumble
{
    [CreateAssetMenu(menuName = "Common/Input/Rumble Pattern")]
    public class RumblePattern : ScriptableObject
    {
        public float highFrequency;
        public float lowFrequency;
        public float duration;
        
        public AnimationCurve curve = AnimationCurve.Constant(1, 1, 1);
        public AnimationCurve curveHigh = AnimationCurve.Constant(1, 1, 1);
        public AnimationCurve curveLow = AnimationCurve.Constant(1, 1, 1);
    }
}