using PointNSheep.BakuEngine.Input;
using UnityEngine.InputSystem;

namespace PointNSheep.BakuEngine.CharacterControls.Core
{
    public abstract class ActionTriggerEvent
    {
    }
    public class InputTriggerEvent : ActionTriggerEvent
    {
        public ComboInput input;
    }
    public class ReleaseChargeEvent : ActionTriggerEvent
    {
        public string input;
        public float charge;
    }
    public class ActionFinishedEvent : ActionTriggerEvent
    {
    }

    public class DirectInputEvent : ActionTriggerEvent
    {
        public InputAction.CallbackContext context;
    }
}