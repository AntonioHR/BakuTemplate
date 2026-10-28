using UnityEngine.InputSystem;

namespace PointNSheep.BakuEngine.BakuVars
{
    public class OnConditionSwitchInput : ConditionListenerBase
    {
        public InputActionAsset input;

        public int[] mapIndices;
        public int[] invertedMapIndices;

        protected override void OnIsDown(bool isFirstTime = false)
        {
            foreach (var i in mapIndices)
            {
                input.actionMaps[i].Disable();
            }
            foreach (var i in invertedMapIndices)
            {
                input.actionMaps[i].Enable();
            }
        }

        protected override void OnIsUp(bool isFirstTime = false)
        {
            foreach (var i in mapIndices)
            {
                input.actionMaps[i].Enable();
            }
            foreach (var i in invertedMapIndices)
            {
                input.actionMaps[i].Disable();
            }
        }

    }
}