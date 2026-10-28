
using PointNSheep.BakuEngine.BakuVars;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.BakuVars
{
    [CreateAssetMenu(menuName = "Common/Variables/Float")]
    public class FloatVariable : BakuVar<float>
    {
        public float defaultValue;

        public override object DefaultValue => defaultValue;

        public float Value { get => TypedValue; set => TypedValue = value; }
    }
}