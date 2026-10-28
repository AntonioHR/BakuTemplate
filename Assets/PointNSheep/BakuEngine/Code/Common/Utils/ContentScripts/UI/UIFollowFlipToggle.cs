using System;
using PointNSheep.BakuEngine.Debugging;
using UnityEngine;

namespace PointNSheep.BakuEngine.Utils {
    [RequireComponent(typeof(UIFollowObject))]
    public class UIFollowFlipToggle : MonoBehaviour {
        [SerializeReference]
        public IToggle[] flippedToRightSideToggles;
        
        private UIFollowObject _followObject;
        private Canvas _canvas;
        private void Awake() {
            _canvas = GetComponentInParent<Canvas>();
            _followObject = GetComponent<UIFollowObject>();
            _followObject.SetToCanvasLeftSide += OnLeftSide;
            _followObject.SetToCanvasRightSide += OnRightSide;
        }

        private void Start()
        {
            SetIsFlippedToRightSide(!_followObject.IsOnLeftSide);
        }

        private void OnRightSide()
        {
            SetIsFlippedToRightSide(true);
        }

        private void OnLeftSide()
        {
            SetIsFlippedToRightSide(false);
        }
        private void SetIsFlippedToRightSide(bool value) {
            foreach (var toggle in flippedToRightSideToggles) {
                toggle.SetOn(value);
            }
        }
    }
}
