using PointNSheep.BakuEngine.UI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PointNSheep.BakuEngine.TimeManipulation
{
    public class ScenePauseMulti<T1, T2> : ScenePauserBase
        where T1 : PopupView
        where T2 : PopupView
    {
        public InputActionReference mainPauseAction;
        public InputActionReference altPauseAction;

        [SerializeField] private bool mainPauseEnabled = true;
        [SerializeField] private bool altPauseEnabled = true;

        public bool AltPauseEnabled { get => altPauseEnabled; set => altPauseEnabled = value; }
        public bool MainPauseEnabled { get => mainPauseEnabled; set => mainPauseEnabled = value; }

        protected override void StopListening()
        {
            mainPauseAction.action.performed -= MainPauseToggle;
            altPauseAction.action.performed -= AltPauseAction;
        }

        protected override void StartListening()
        {
            mainPauseAction.action.performed += MainPauseToggle;
            altPauseAction.action.performed += AltPauseAction;
        }


        private void MainPauseToggle(InputAction.CallbackContext obj)
        {
            if(MainPauseEnabled)
                Toggle<T1>();
        }
        private void AltPauseAction(InputAction.CallbackContext obj)
        {
            if(AltPauseEnabled)
                Toggle<T2>();
        }

        public void PauseMain()
        {
            if(MainPauseEnabled)
                TriggerPause<T1>();
        }
        
        public void UnpauseMain()
        {
            if(MainPauseEnabled)
                TriggerUnpause<T1>();
        }


    }
}