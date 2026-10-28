
using PointNSheep.BakuEngine.BakuVars;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.BakuVars
{
    [CreateAssetMenu(menuName = "Common/Variables/Integer")]
    public class IntegerVariable : BakuVar<int>
    {
        public int defaultValue;
        public int Value { get => TypedValue; set => TypedValue = value; }

        public override object DefaultValue => defaultValue;
    }
}