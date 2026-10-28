using PointNSheep.BakuEngine.CharacterControls.Core;
using PointNSheep.BakuEngine.Input;

namespace PointNSheep.BakuEngine.CharacterControls
{
    public class InputTrigger : IActionTrigger
    {
        private ComboInputDescription inputTrigger;

        public InputTrigger(ComboInputDescription inputTrigger)
        {
            this.inputTrigger = inputTrigger;
        }

        public bool Check(ActionContext context)
        {
            var inputEvent = context.Event as InputTriggerEvent;
            if (inputEvent != null)
                return inputTrigger.Matches(inputEvent.input);
            else 
                return false;

        }

        public void OnTriggered(ActionContext context)
        {
            InputTriggerEvent ev = (InputTriggerEvent)context.Event;
            context.ComboActionsController._inputRunnerCache.ConsumeInput((ev.input));
        }
    }
}