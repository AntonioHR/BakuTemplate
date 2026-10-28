using System.Linq;
using PointNSheep.BakuEngine.BakuVars;
using PointNSheep.BakuEngine.Common.Core;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PointNSheep.BakuEngine.Input
{
    [CreateAssetMenu(menuName = "Common/Input/InputConfig")]
    public class InputServiceConfigs : BakuConfigs
    {
        public InputActionAsset playerInputAsset;
        public ControlSchemeIdVar controlSchemeVar;
        public GenericDictionary<string, ControlSchemeId> idsTable;
        public GenericDictionary<ControlSchemeId, InputActionsDisplaySetBase> displaySets;
        [Dropdown(nameof(GetActionMapOptions))]
        public string startingActionMap;


        private static string[] GetActionMapOptions()
        {
            return InputSystem.actions.actionMaps.Select(am => am.name).ToArray();
        }
    }
}
