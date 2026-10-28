using System;
using UnityEngine;
using UnityEngine.InputSystem;
using PointNSheep.BakuEngine.UI;
using PointNSheep.BakuEngine.UI.Focus;
using TriInspector;
using UnityEngine.EventSystems;
using Zenject;

namespace PointNSheep.BakuEngine
{
    namespace PointNSheep.Common.UI
    {
        public class ReturnWithInput : MonoBehaviour
        {
            public enum Mode
            {
                Popup,
                ObjectToggle,
                PopFocus
            }

            [InjectOptional]
            private IFocusTargeter _focusTargeter;

            public Mode mode;
            public bool requireFocus;
            [ShowIf(nameof(requireFocus))]
            public bool workWithAnyGroupInPopup = true;
            public bool requireCanvasSelection = false;
            public InputActionReference[] closeActions;
            private PopupView _popupView;
            private Canvas _canvas;
            private FocusTarget _focusTarget;

            private void Start()
            {
                _canvas = GetComponentInParent<Canvas>();
                if (mode == Mode.Popup)
                {
                    _popupView = GetComponent<PopupView>();
                    Debug.Assert(_popupView != null);
                }

                if (mode == Mode.PopFocus)
                {
                    _focusTarget = GetComponentInParent<FocusTarget>();
                }

                foreach (var input in closeActions)
                {
                    input.action.Enable();
                    input.action.performed += OnCloseInput;
                }
            }

            private void OnDestroy()
            {
                foreach (var input in closeActions)
                {
                    input.action.Enable();
                    input.action.performed -= OnCloseInput;
                }
            }

            private void OnCloseInput(InputAction.CallbackContext obj)
            {
                if (!enabled)
                    return;

                if (requireFocus && !HasFocus)
                {
                    return;
                }

                if (requireCanvasSelection && !HasSelection)
                    return;

                switch (mode)
                {
                    case Mode.Popup:
                        _popupView.Close();
                        break;
                    case Mode.ObjectToggle:
                        gameObject.SetActive(false);
                        break;
                    case Mode.PopFocus:
                        _focusTarget.TryRemoveFocus();
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }

            public bool HasSelection
            {
                get
                {
                    var obj = EventSystem.current.currentSelectedGameObject;
                    if (obj == null)
                        return false;
                    
                    return obj.GetComponentInParent<Canvas>() == _canvas;
                }
            }

            public bool HasFocus
            {
                get
                {
                    var target = _focusTargeter.CurrentTarget;
                    
                    if (workWithAnyGroupInPopup && _popupView != null)
                    {
                        PopupView activePopupView = target != null ? target.GetComponentInParent<PopupView>() : null;
                        return activePopupView == _popupView;
                    }
                    
                    return target == GetComponentInParent<FocusTarget>();
                }
            }
        }
    }
}
