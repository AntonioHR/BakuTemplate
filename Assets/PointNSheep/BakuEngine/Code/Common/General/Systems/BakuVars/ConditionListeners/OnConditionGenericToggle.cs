using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.BakuVars
{
    public class OnConditionGenericToggle : ConditionListenerBase {
        [SerializeReference] public IToggle toggle;

        protected override void OnIsDown(bool isFirstTime = false)
        {
            toggle.SetOn(false);
            }

        protected override void OnIsUp(bool isFirstTime = false)
        {
            toggle.SetOn(true);
        }

    }
}