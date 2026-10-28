using System;
using TriInspector;
using UnityEngine;
using UnityEngine.UI;

namespace PointNSheep.BakuEngine.UI
{
    [RequireComponent(typeof(ScrollRect))]
    public class ScrollCenterer : MonoBehaviour
    {
        public bool resetPositionOnStart = true;
        public RectTransform maskTransform;
        public ScrollMode mode;
        [ShowIf(nameof(mode), ScrollMode.Smooth)]public  float smoothTime = 1;
        public enum ScrollMode
        {
            Instant,
            Smooth
        }

        private ScrollRect _scrollRect;
        private RectTransform _scrollTransform;
        private RectTransform _content;
        private Vector2 _targetNormalizedPosition;
        private Vector2 _normalizedPosVelocity;
        private Vector2 _scrollPos;
        private bool _scrolling;

        public void CenterOnItem(RectTransform target, bool instant = false)
        {
            // Item is here
            var itemCenterPositionInScroll = GetWorldPointInWidget(_scrollTransform, GetWidgetWorldPoint(target));
            // But must be here
            var targetPositionInScroll = GetWorldPointInWidget(_scrollTransform, GetWidgetWorldPoint(maskTransform));
            // So it has to move this distance
            var difference = targetPositionInScroll - itemCenterPositionInScroll;
            difference.z = 0f;
 
            //clear axis data that is not enabled in the scrollrect
            if (!_scrollRect.horizontal)
            {
                difference.x = 0f;
            }
            if (!_scrollRect.vertical)
            {
                difference.y = 0f;
            }
 
            var normalizedDifference = new Vector2(
                difference.x / (_content.rect.size.x - _scrollTransform.rect.size.x),
                difference.y / (_content.rect.size.y - _scrollTransform.rect.size.y));
 
            var newNormalizedPosition = _scrollRect.normalizedPosition - normalizedDifference;
            if (_scrollRect.movementType != ScrollRect.MovementType.Unrestricted)
            {
                newNormalizedPosition.x = Mathf.Clamp01(newNormalizedPosition.x);
                newNormalizedPosition.y = Mathf.Clamp01(newNormalizedPosition.y);
            }

            if (!instant)
                ScrollToPosition(newNormalizedPosition);
            else
                SetToPositionInstantly(newNormalizedPosition);
        }
        

        public void MoveAbsolute(Vector2 offset)
        { 
            MoveRelative(TransformOffsetAbsoluteToNormalized(offset));
        }

        public void MoveRelative(Vector2 offset)
        {
            Vector2 newNormalizedPosition;
            if(mode == ScrollMode.Smooth && _scrolling)
                newNormalizedPosition= _targetNormalizedPosition + offset;
            else
            {
                newNormalizedPosition = _scrollRect.normalizedPosition + offset;
            }
            newNormalizedPosition = new Vector2(Mathf.Clamp01(newNormalizedPosition.x), Mathf.Clamp01(newNormalizedPosition.y));
            ScrollToPosition(newNormalizedPosition);
        }

        private Vector2 TransformOffsetNormalizedToAbsolute(Vector2 normalizedOffset)
        {
            return normalizedOffset * (_content.rect.size - _scrollTransform.rect.size);
        }
        private Vector2 TransformOffsetAbsoluteToNormalized(Vector2 normalizedOffset)
        {
            return normalizedOffset / (_content.rect.size - _scrollTransform.rect.size);
        }

        private void ScrollToPosition(Vector2 newNormalizedPosition)
        {
            switch (mode)
            {
                case ScrollMode.Instant:
                    SetToPositionInstantly(newNormalizedPosition);
                    break;
                case ScrollMode.Smooth:
                    var prev = _targetNormalizedPosition;
                    if(Vector2.Distance(prev, newNormalizedPosition) < .001f)
                        break;
                    _targetNormalizedPosition = newNormalizedPosition;
                    _scrolling = true;
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private void SetToPositionInstantly(Vector2 newNormalizedPosition)
        {
            _scrollRect.normalizedPosition = newNormalizedPosition;
        }

        private void Awake()
        {
            _scrollRect = GetComponent<ScrollRect>();
            _scrollTransform = _scrollRect.transform as RectTransform;
            _content = _scrollRect.content;
            Reset();
        }

        private void Start()
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(_scrollRect.content);
            if (resetPositionOnStart)
            {
                SetToPositionInstantly(Vector2.zero);
            }
        }

        private void Update()
        {
            if (mode == ScrollMode.Smooth && _scrolling)
            {
                UpdateSmoothScroll();
            }
        }

        private void UpdateSmoothScroll()
        {
            const double snapThreshold = .001f;
            var newPos = Vector2.SmoothDamp(_scrollRect.normalizedPosition, _targetNormalizedPosition,
                ref _normalizedPosVelocity, .2f, 100, Time.unscaledDeltaTime);
            if (Vector2.Distance(_scrollRect.normalizedPosition, _targetNormalizedPosition) < snapThreshold)
            {
                _scrolling = false;
                newPos = _targetNormalizedPosition;
                _normalizedPosVelocity = Vector2.zero;
            }
            _scrollRect.normalizedPosition = newPos;
        }


        private void Reset()
        {
            if (maskTransform == null)
            {
                var mask = GetComponentInChildren<Mask>(true);
                if (mask)
                {
                    maskTransform = mask.rectTransform;
                }
                if (maskTransform == null)
                {
                    var mask2D = GetComponentInChildren<RectMask2D>(true);
                    if (mask2D)
                    {
                        maskTransform = mask2D.rectTransform;
                    }
                }
            }
        }
        private Vector3 GetWidgetWorldPoint(RectTransform target)
        {
            //pivot position + item size has to be included
            var pivotOffset = new Vector3(
                (0.5f - target.pivot.x) * target.rect.size.x,
                (0.5f - target.pivot.y) * target.rect.size.y,
                0f);
            var localPosition = target.localPosition + pivotOffset;
            return target.parent.TransformPoint(localPosition);
        }
        private Vector3 GetWorldPointInWidget(RectTransform target, Vector3 worldPoint)
        {
            return target.InverseTransformPoint(worldPoint);
        }
    }
}