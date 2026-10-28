using PointNSheep.BakuEngine.BakuVars;
using UnityEngine;

namespace PointNSheep.BakuEngine.BakuVars
{
    [CreateAssetMenu(menuName = "Common/Variables/Boolean")]
    public class BoolVariable : BakuVar<bool>
    {
        public bool defaultValue = false;

        public bool Value { get => TypedValue; set => TypedValue = value; }

        public override object DefaultValue => defaultValue;

        
    }
}