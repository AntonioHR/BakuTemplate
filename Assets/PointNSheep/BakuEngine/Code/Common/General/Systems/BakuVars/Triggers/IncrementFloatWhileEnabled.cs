using UnityEngine;

namespace PointNSheep.BakuEngine.BakuVars
{
    public class IncrementFloatWhileEnabled : MonoBehaviour
    {
        public FloatVariable variable;
        public float amount;

        private void OnEnable()
        {
            variable.Value += amount;
        }
        private void OnDisable()
        {
            variable.Value -= amount;
        }
    }
}