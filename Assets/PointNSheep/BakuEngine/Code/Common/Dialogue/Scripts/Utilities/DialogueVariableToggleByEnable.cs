using UnityEngine;

namespace PointNSheep.Common.Dialogue.Utilities
{
    public class DialogueVariableToggleByEnable : MonoBehaviour
    {
        private IYarnVariableAccess _varAccess;

        public string varId;
        public bool invert;

        private void Start()
        {   
            SetToggle(true);
        }
        private void OnEnable()
        {
            if (_varAccess != null)
            {
                SetToggle(true);
            }
        }
        private void OnDisable()
        {
            if(_varAccess != null)
                SetToggle(false);
        }


        private void SetToggle(bool value)
        {
            _varAccess.SetBoolVariable(varId, value ^ invert);
        }

    }
}