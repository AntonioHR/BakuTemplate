using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.Debugging
{
    public class ConsoleLogTriggerGeneric : BakuTriggerGeneric
    {
        public string message ="Log Triggered";

        protected override void OnTriggered()
        {
            Debug.Log(message, gameObject);
        }
    }
}