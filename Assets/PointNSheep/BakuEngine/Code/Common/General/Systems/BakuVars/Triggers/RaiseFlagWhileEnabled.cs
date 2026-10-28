using UnityEngine;

namespace PointNSheep.BakuEngine.BakuVars
{
    public class RaiseFlagWhileEnabled : MonoBehaviour
    {
        public FlagVariable variable;


        private void OnEnable()
        {
            variable.Raise();
        }
        private void OnDisable()
        {
            variable.Lower();
        }
    }
}