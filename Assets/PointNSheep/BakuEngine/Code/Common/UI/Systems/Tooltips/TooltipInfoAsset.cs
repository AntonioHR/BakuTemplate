using System.Collections.Generic;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.UI.Tooltips {
    
    [CreateAssetMenu(menuName = Paths.ScriptableObjectAny+"Tooltips/Info Asset")]
    public class TooltipInfoAsset : ScriptableObject, ITooltipInfo {
        
        [SerializeField] string title;
        [TextArea]
        [SerializeField] string content;
        [SerializeField] List<string> tags;

        public string Title => title;
        public string Content => content;
        public List<string> Tags => tags;
    }
}
