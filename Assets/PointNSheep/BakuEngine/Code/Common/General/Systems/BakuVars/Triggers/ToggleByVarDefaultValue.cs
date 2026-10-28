using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.BakuVars
{
    public class ToggleByVarDefaultValue : BakuTriggerGeneric
    {
        public BoolVariable variable;
        public bool invert;

        public GameObject[] targets;

        protected override void OnTriggered()
        {
            foreach (var t in targets)
            {
                t.gameObject.SetActive(variable.defaultValue ^ invert);
            }
        }
    }
}