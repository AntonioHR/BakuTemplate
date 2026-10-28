using PointNSheep.BakuEngine.UI;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PointNSheep.BakuEngine.TimeManipulation
{
    public class ScenePauserSingle<T>: ScenePauserBase
        where T:PopupView
    {
        public InputActionReference pauseAction;
        public InputMode inputMode = InputMode.Toggle;
        public enum InputMode { PauseOnly, Toggle}


        protected override void StartListening()
        {
            pauseAction.action.performed += OnPauseInput;
        }

        protected override void StopListening()
        {
            pauseAction.action.performed -= OnPauseInput;
        }

        private void OnPauseInput(InputAction.CallbackContext obj)
        {
            if(inputMode == InputMode.Toggle || !IsPaused)
                Toggle<T>();
        }

    }
}