using PointNSheep.BakuEngine.BakuVars;
using UnityEngine;

namespace PointNSheep.BakuEngine.BakuVars
{
    [CreateAssetMenu(menuName = "Common/Variables/Flag")]
    public class FlagVariable : BakuVar<int>
    {

        public bool IsUp => TypedValue > 0;


        public void ForceValueTo(bool value)
        {
            TypedValue = value ? 1 : 0;
        }
        public void Raise()
        {
            TypedValue++;
        }
        public void Lower()
        {
            TypedValue--;
        }
        public void Reset()
        {
            TypedValue = 0;
        }
    }
}