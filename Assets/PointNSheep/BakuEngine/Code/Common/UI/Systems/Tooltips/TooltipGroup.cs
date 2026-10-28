using System.Linq;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.UI.Tooltips
{
    public class TooltipGroup : MonoBehaviour
    {
        public ItemElsGroup tooltips;
        private RectTransform rectTransf;
        private UIFollowObject uiFollow;
        private UIFollowFlipToggle _flipToggle;

        private void Awake()
        {
            rectTransf = GetComponent<RectTransform>();
            uiFollow = gameObject.GetOrAddComponent<UIFollowObject>();
            _flipToggle = GetComponent<UIFollowFlipToggle>();
        }

        public void Show(ITooltipInfo[] info)
        {
            tooltips.SpawnItems(info);
        }
        public void MoveTo(RectTransform target, bool attach = false)
        {
            rectTransf.CopyRectFrom(target);
            uiFollow.enabled = attach;
            uiFollow.target = target;
        }
    }

}
