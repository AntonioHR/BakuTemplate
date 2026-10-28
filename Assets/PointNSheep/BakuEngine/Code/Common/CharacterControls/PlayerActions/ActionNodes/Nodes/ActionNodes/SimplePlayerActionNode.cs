using PointNSheep.BakuEngine.CharacterControls.Core;
using PointNSheep.BakuEngine.Input;

namespace PointNSheep.BakuEngine.CharacterControls
{
    public class SimplePlayerActionNode : ConcreteActionNodeBase
    {
        public ComboInputDescription inputTrigger;

        protected override IActionTrigger BuildTrigger()
        {
            return new InputTrigger(inputTrigger);
        }
    }
}