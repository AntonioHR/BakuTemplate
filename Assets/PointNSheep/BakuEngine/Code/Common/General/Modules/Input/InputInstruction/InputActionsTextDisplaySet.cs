using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PointNSheep.BakuEngine.Input
{
    [CreateAssetMenu(menuName = "Bloodless/Input/Input Display - Text Set")]
    public class InputActionsTextDisplaySet : InputActionsDisplaySetBase
    {
        public GenericDictionary<InputActionReference, string> strings;

        protected override bool TryPerformSetup(InputInstructionElement element)
        {   
            if (strings.TryGetValue(element.InputActionRef, out string localizedString))
            {
                element.SetupAction(localizedString);
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}