using PointNSheep.BakuEngine.Debugging;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace PointNSheep.BakuEngine.UI.SelectionEffects
{
    public class ScrollToMeWhenSelected : SelectionEffect
    {
        [FormerlySerializedAs("extraPadding")] public Vector2 _extraPadding = new Vector2(5, 5);
        public bool useCustomPaddingForDown = false;
        [ShowIf(nameof(useCustomPaddingForDown))]
        public Vector2 _extraPaddingDown = new Vector2(5, 5);

        public bool forceInstantScroll = false;
        private ScrollRect scrollRect;
        private RectTransform scrollRectTransform;

        private RectTransform rectTransform;
        private ScrollCenterer centerer;

        protected override void OnAwake()
        {
            scrollRect = GetComponentInParent<ScrollRect>();
            centerer = scrollRect.GetComponent<ScrollCenterer>();
            PnSDebugging.Assert(centerer != null, "ScrollRect must have ScrollCenterer component", gameObject, category:"UI");
            scrollRectTransform = scrollRect.GetComponent<RectTransform>();
            rectTransform = GetComponent<RectTransform>();
        }

        protected override void OnApply(bool value)
        {
            if(value == true && this.isActiveAndEnabled)
            {
                ScrollToMe();
            }
        }

        private void ScrollToMe()
        {
            if(!object.Equals(centerer, null))
                centerer.CenterOnItem(rectTransform, instant:forceInstantScroll);
            else
                SnapTo(rectTransform);
        }
        public void SnapTo(RectTransform target)
        {
            var contentPanel = scrollRect.content;
            Canvas.ForceUpdateCanvases();

            Rect rect = scrollRectTransform.rect;

            Vector2 targetSize = target.rect.size;
            
            //Get both positions in scrollRect Space
            Vector2 targetPos = (Vector2)scrollRect.transform.InverseTransformPoint(target.position);
            Vector2 contentPos = scrollRect.transform.InverseTransformPoint(contentPanel.position);
            
            //Find the opposite corners in scrollRect Space
            Vector2 t0 = targetPos + (targetSize * 0.5f + ExtraPaddingUp);
            Vector2 t1 = targetPos - (targetSize * 0.5f + ExtraPaddingDown);
            
            //Find the two possible final positions
            Vector2 end0 = contentPos - targetPos               - (targetSize * 0.5f + ExtraPaddingUp);
            Vector2 end1 = contentPos - (targetPos + rect.size) + (targetSize * 0.5f + ExtraPaddingDown);


            Vector2 endPos = contentPanel.anchoredPosition;
            if (scrollRect.horizontal && !(rect.Contains(t0.WithY(rect.center.y)) && rect.Contains(t1.WithY(rect.center.y))))
            {
                endPos.x = targetPos.x < 0 ? end1.x : end0.x;
            }
            if (scrollRect.vertical && !(rect.Contains(t0.WithX(rect.center.x)) && rect.Contains(t1.WithX(rect.center.x))))
            {
                endPos.y = targetPos.y < 0 ? end1.y : end0.y;
            }

            contentPanel.anchoredPosition = endPos;
        }

        public Vector2 ExtraPaddingUp => _extraPadding;
        public Vector2 ExtraPaddingDown => useCustomPaddingForDown ? _extraPaddingDown : _extraPadding;

        //[RequireComponent(typeof(TabPanel))]
        //[RequireComponent(typeof(ScrollRect))]
        //public class ScrollToShowTabs : MonoBehaviour
        //{
        //    private TabPanel tabPanel;
        //    private ScrollRect scrollRect;

        //    private void Start()
        //    {
        //        tabPanel = GetComponent<TabPanel>();
        //        scrollRect = GetComponent<ScrollRect>();
        //        tabPanel.tabChangedEvent.AddListener(Refresh);
        //        Refresh();
        //    }

        //    private void Refresh()
        //    {
        //        SnapTo(tabPanel.ActiveTabEl.GetComponent<RectTransform>());
        //    }

        //    public void SnapTo(RectTransform target)
        //    {
        //        var contentPanel = scrollRect.content;
        //        Canvas.ForceUpdateCanvases();
        //        var targetPos = (Vector2)scrollRect.transform.InverseTransformPoint(contentPanel.position)
        //                - (Vector2)scrollRect.transform.InverseTransformPoint(target.position);

        //        contentPanel.anchoredPosition = contentPanel.anchoredPosition.WithX(targetPos.x);
        //    }
        //}
    }
}