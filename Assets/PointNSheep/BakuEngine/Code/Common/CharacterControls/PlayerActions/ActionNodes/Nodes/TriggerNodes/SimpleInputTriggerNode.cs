using PointNSheep.BakuEngine.CharacterControls.Core;
using PointNSheep.BakuEngine.Input;

namespace PointNSheep.BakuEngine.CharacterControls
{
    public class SimpleInputTriggerNode : ActionTriggerNodeBase
    {
        public ComboInputDescription inputTrigger;

        public override IActionTrigger BuildTrigger()
        {
            return new InputTrigger(inputTrigger);
        }
    }
}