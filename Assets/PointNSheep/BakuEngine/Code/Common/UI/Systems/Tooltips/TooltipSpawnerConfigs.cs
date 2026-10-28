using System;
using PointNSheep.BakuEngine.Common.Core;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using UnityEngine;

namespace PointNSheep.BakuEngine.UI.Tooltips {
    [CreateAssetMenu(menuName = Paths.ScriptableObjectConfigs+"Tooltips")]
    public class TooltipSpawnerConfigs : BakuConfigs {
        
        [Dropdown(nameof(CanvasNames))]
        public string canvasId;
        public TooltipGroup tooltipGroupPrefab;
        
        private static string[] CanvasNames => GlobalCanvasIdsEditorHelper._GetCanvasIdsStatic();
    }
}
