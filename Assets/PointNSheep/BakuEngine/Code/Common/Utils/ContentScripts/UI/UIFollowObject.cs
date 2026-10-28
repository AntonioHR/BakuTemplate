using System;
using UnityEngine;

namespace PointNSheep.BakuEngine.Utils
{
    public class UIFollowObject: MonoBehaviour
    {
        public event Action SetToCanvasLeftSide;
        public event Action SetToCanvasRightSide;
        public event Action<bool> ForcedUnderChanged;
        
        public enum UpdateMethod { LateUpdate, FixedUpdate, Both }

        public UpdateMethod updateMethod = UpdateMethod.LateUpdate;
        public Vector2 offset;
        public Transform target;
        public float snapThreshold = 50;
        private const float FlipTolerance = .06f;
        private RectTransform _rectTransf;
        private Transform _prevTarget;
        
        Observable<bool> _isOnLeftSide;
        Observable<bool> _isForcedUnder;
        private Vector3 _targetScreenPos;
        private Vector3 _currentVelocity;
        // private bool _isOverlay;
        private Canvas _myCanvas;
        private Canvas _targetCanvas;
        private bool _justEnabled;
        public bool IsOnLeftSide => _isOnLeftSide.Value;

        private void Awake()
        {
            _rectTransf = GetComponent<RectTransform>();
            _myCanvas = GetComponentInParent<Canvas>();
            _isOnLeftSide = new Observable<bool>(true, OnIsOnLeftSideChanged);
            _isForcedUnder = new Observable<bool>(true, OnIsForcedUnderChanged);
        }

        private void OnEnable()
        {
            _justEnabled = true;
        }

        private void Update()
        {
            RefreshTargetPosition();
        }
        
        private void LateUpdate()
        {
            if (updateMethod == UpdateMethod.FixedUpdate || updateMethod == UpdateMethod.Both || _justEnabled)
            {
                _justEnabled = false;
                Refresh();
            }
        }

        private void FixedUpdate()
        {
            if(updateMethod == UpdateMethod.LateUpdate || updateMethod == UpdateMethod.Both)
                Refresh();
        }

        public void Refresh() {
            DoTargetRefreshCheck();
            RefreshTargetPosition();
            MoveToTarget();
            ConstrainToScreen();
        }
        private void DoTargetRefreshCheck() {
            if (target != _prevTarget) {
                _targetCanvas = target.GetComponentInParent<Canvas>();
                _prevTarget = target;
            }
        }

        private void RefreshTargetPosition()
        {
            if (target == null)
                return;

            if (_targetCanvas?.renderMode == RenderMode.ScreenSpaceOverlay) {
                _targetScreenPos = target.position + (Vector3)offset;
            } else {
                _targetScreenPos = Camera.main.WorldToScreenPoint(target.position) + (Vector3)offset;
            }

            CheckFlip();
        }

        private void ConstrainToScreen()
        {
            Vector2 offset = _rectTransf.ConstrainToParent();
            _isForcedUnder.Value = offset.y < - _rectTransf.rect.height;
        }

        private void MoveToTarget()
        {
            switch (_myCanvas.renderMode)
            {
                case RenderMode.ScreenSpaceOverlay:
                    _rectTransf.position = _rectTransf.position.MoveOrSnap(_targetScreenPos, ref _currentVelocity, snapThreshold);
                    break;
                case RenderMode.ScreenSpaceCamera:
                    _rectTransf.anchoredPosition = _rectTransf.ScreenToAnchoredPosition(_myCanvas, _targetScreenPos);
                    break;
                case RenderMode.WorldSpace:
                    throw new NotImplementedException();
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private void CheckFlip()
        {
            float side = _targetScreenPos.x / Camera.main.pixelWidth;

            if (Mathf.Abs(side - .5f) > FlipTolerance)
                _isOnLeftSide.Value = side < .5f;
        }

        private void OnIsOnLeftSideChanged(bool previousValue, bool newValue)
        {
            if(newValue == true)
            {
                SetToCanvasLeftSide?.Invoke();
            } else
            {
                SetToCanvasRightSide?.Invoke();
            }
        }
        private void OnIsForcedUnderChanged(bool previousValue, bool newValue)
        {
            ForcedUnderChanged?.Invoke(newValue);
        }
    }
}
