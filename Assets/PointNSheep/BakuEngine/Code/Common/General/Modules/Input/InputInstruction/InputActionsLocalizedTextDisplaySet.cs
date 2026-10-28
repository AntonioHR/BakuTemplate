using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Localization;

namespace PointNSheep.BakuEngine.Input
{
    [CreateAssetMenu(menuName = "Bloodless/Input/Input Display - Localized Text Set")]
    public class InputActionsLocalizedTextDisplaySet : InputActionsDisplaySetBase
    {
        public GenericDictionary<InputActionReference, LocalizedString> strings;

        protected override bool TryPerformSetup(InputInstructionElement element)
        {   
            if (strings.TryGetValue(element.InputActionRef, out LocalizedString localizedString))
            {
                element.SetupAction(localizedString.GetLocalizedString());
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}