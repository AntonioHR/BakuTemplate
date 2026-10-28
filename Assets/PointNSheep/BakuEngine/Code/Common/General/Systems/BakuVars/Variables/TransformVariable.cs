
using PointNSheep.BakuEngine.BakuVars;
using UnityEngine;

namespace PointNSheep.BakuEngine.BakuVars
{

    [CreateAssetMenu(menuName = "Common/Variables/Transform")]
    public class TransformVariable : BakuVar<Transform>
    {
        public Transform Value { get => TypedValue; set => TypedValue = value; }
    }
}