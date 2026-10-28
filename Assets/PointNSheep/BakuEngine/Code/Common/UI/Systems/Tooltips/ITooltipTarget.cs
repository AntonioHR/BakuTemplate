using UnityEngine;

namespace PointNSheep.BakuEngine.UI.Tooltips {
    public interface ITooltipTarget {
        ITooltipInfo[] GetTooltipInfos();
        RectTransform rectTransform { get; }
    }
}
