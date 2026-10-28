using System;
using UnityEngine;
using UnityEngine.InputSystem;
using PointNSheep.BakuEngine.UI;
using UnityEngine.UI;
using Zenject;

namespace PointNSheep.BakuEngine
{
    namespace PointNSheep.Common.UI
    {
        [RequireComponent(typeof(Button))]
        public class ClosePopupButton : MonoBehaviour
        {
            private PopupView _popupView;
            private Button _button;

            private void Start()
            {
                _button = GetComponent<Button>();
                _button.onClick.AddListener(OnCloseInput);
                _popupView = GetComponentInParent<PopupView>();
            }

            private void OnCloseInput()
            {
                if (!enabled)
                    return;

                _popupView.Close();
            }
        }
    }
}
