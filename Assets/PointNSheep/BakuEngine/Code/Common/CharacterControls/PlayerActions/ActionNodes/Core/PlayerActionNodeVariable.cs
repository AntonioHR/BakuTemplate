using PointNSheep.BakuEngine.BakuVars;
using PointNSheep.BakuEngine.BakuVars;
using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls.Core
{
    [CreateAssetMenu(menuName ="BakuEngine/Actions/Variables/Player Action Node")]
    public class PlayerActionNodeVariable : BakuVar<PlayerActionNodeBase>
    {
        public PlayerActionNodeBase Value { get => TypedValue; set => TypedValue = value; }
    }

}