using UnityEngine;

namespace PointNSheep.BakuEngine.BakuVars
{
    public class BooleanToggle : MonoBehaviour
    {
        public BoolVariable variable;


        public void Fire()
        {
            variable.Value = !variable.Value;
        }
    }
}