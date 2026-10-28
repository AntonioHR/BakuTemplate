using System.Linq;
using UnityEngine;

namespace PointNSheep.BakuEngine.Utils
{
    public static class RectTransformExtensions
    {
        public static Vector2 ConstrainToParent(this RectTransform rectTransf)
        {
            RectTransform parent = (RectTransform) rectTransf.parent;
            Rect rect = rectTransf.GetParentSpaceRectCenteredPivot();

            Vector2 minOffset = parent.rect.min - rect.min;
            minOffset = new Vector2(Mathf.Max(0, minOffset.x), Mathf.Max(0, minOffset.y));
            rectTransf.anchoredPosition += minOffset;


            Vector2 maxOffset = parent.rect.max - rect.max;
            maxOffset = new Vector2(Mathf.Min(0, maxOffset.x), Mathf.Min(0, maxOffset.y));
            rectTransf.anchoredPosition += maxOffset;

            return maxOffset + minOffset;
        }
        public static Rect GetParentSpaceRectCenteredPivot(this RectTransform rectTransf)
        {
            RectTransform parent = (RectTransform)rectTransf.parent;
            Vector2 anchorParentPos = rectTransf.anchorMin - parent.pivot;
            anchorParentPos = Vector2.Scale(anchorParentPos, parent.rect.size);
            Vector2 anchor = rectTransf.anchoredPosition + anchorParentPos;


            Vector2 pivot = rectTransf.pivot;
            Vector2 size = rectTransf.rect.size;
            Vector2 min = anchor - Vector2.Scale(pivot, size);

            return new Rect(min, size);
        }

        public static Rect GetScreenSpaceRect(this RectTransform rectTransform, Canvas canvas)
        {
            var worldCorners = new Vector3[4];
            rectTransform.GetWorldCorners(worldCorners);
            
            var min = RectTransformUtility.WorldToScreenPoint(canvas.worldCamera, worldCorners[0]);
            var max = RectTransformUtility.WorldToScreenPoint(canvas.worldCamera, worldCorners[2]);
            
            return new Rect(min, max - min);
        }
        public static Rect WorldToScreenRect(this Canvas canvas, Rect rect)
        {
            var min = canvas.WorldToScreenPointWithCheck(rect.min);
            var max = canvas.WorldToScreenPointWithCheck(rect.max);
            return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
        }
        
        
        public static void CopyRectFrom(this RectTransform self, RectTransform target) {
            var parent = self.parent;
            self.transform.SetParent(target, true);
            var r = target.rect;
            self.sizeDelta = r.size;
            self.pivot = target.pivot;
            self.position = target.position;
            self.transform.SetParent(parent, true);
        }
        
        
        public static void SetToExpanded(this RectTransform self) {
            self.anchorMin = Vector2.zero;
            self.anchorMax = Vector2.one;
            self.sizeDelta = Vector2.zero;
            self.anchoredPosition = Vector2.zero;
        }
        
        public static void SetToLeftOfParent(this RectTransform self) {
            var prevAnchor = self.anchorMin.x;
            self.anchorMin = self.anchorMin.WithX(0);
            self.anchorMax = self.anchorMin.WithX(0);
            self.pivot = self.anchorMin.WithX(1);

            //This means we moved the anchor and should flip the position offset
            if (prevAnchor > .5f) {
                self.anchoredPosition = self.anchoredPosition.FlipX();
            }
        }
        public static void SetToRightOfParent(this RectTransform self) {
            var prevAnchor = self.anchorMin.x;
            self.anchorMin = self.anchorMin.WithX(1);
            self.anchorMax = self.anchorMin.WithX(1);
            self.pivot = self.anchorMin.WithX(0);
            
            //This means we moved the anchor and should flip the position offset
            if (prevAnchor < .5f) {
                self.anchoredPosition = self.anchoredPosition.FlipX();
            }
        }
        public static void SetToBottomOfParent(this RectTransform self) {
            var prevAnchor = self.anchorMin.y;
            self.anchorMin = self.anchorMin.WithY(0);
            self.anchorMax = self.anchorMin.WithY(0);
            self.pivot = self.anchorMin.WithY(1);
            
            //This means we moved the anchor and should flip the position offset
            if (prevAnchor > .5f) {
                self.anchoredPosition = self.anchoredPosition.FlipY();
            }
        }
        public static void SetToTopOfParent(this RectTransform self) {
            var prevAnchor = self.anchorMin.y;
            
            self.anchorMin = self.anchorMin.WithY(1);
            self.anchorMax = self.anchorMin.WithY(1);
            self.pivot = self.anchorMin.WithY(0);
            
            //This means we moved the anchor and should flip the position offset
            if (prevAnchor < .5f) {
                self.anchoredPosition = self.anchoredPosition.FlipY();
            }
        }
        
        public static Vector2 WorldToScreenPointWithCheck(this Canvas canvas, Vector3 pos) {
            if (canvas.renderMode == RenderMode.ScreenSpaceOverlay) {
                var size = canvas.renderingDisplaySize;
                return Vector2.Scale(pos, new Vector2(1/size.x, 1/size.y));
            } else {
                return RectTransformUtility.WorldToScreenPoint(canvas.worldCamera, pos);
            }
        }
        
        public static Vector2 ScreenToAnchoredPosition(this RectTransform r, Canvas canvas, Vector2 pos) {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                r.parent as RectTransform,
                pos,
                canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera,
                out var parentLocalPoint
            );
    
            // Account for anchors by getting the anchor position in parent space
            var parent = r.parent as RectTransform;
            var anchorMin = Vector2.Scale(r.anchorMin, parent.rect.size);
            var anchorMax = Vector2.Scale(r.anchorMax, parent.rect.size);
            var anchorCenter = (anchorMin + anchorMax) * 0.5f;
    
            // Offset from parent's pivot to bottom-left corner
            var parentPivotOffset = Vector2.Scale(parent.pivot, parent.rect.size);
            var anchorWorldPos = anchorCenter - parentPivotOffset;
            
            return  parentLocalPoint - anchorWorldPos;
        }
    }
}
