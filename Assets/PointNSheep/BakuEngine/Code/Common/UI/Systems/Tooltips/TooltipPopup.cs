using System;
using PointNSheep.BakuEngine.Core;
using PointNSheep.BakuEngine.UI.Labels;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.UI.Tooltips {
    
    [ProjectService]
    public class TooltipSpawner : BakuService<TooltipSpawnerConfigs> {
        private RectTransform _tooltipsParent;
        private readonly GlobalCanvasService _globalCanvasService;
        private readonly IInstantiator _instantiator;

        public TooltipSpawner(TooltipSpawnerConfigs configs, GlobalCanvasService globalCanvasService, IInstantiator instantiator) : base(configs)
        {
            _globalCanvasService = globalCanvasService;
            _instantiator = instantiator;
        }

        [Inject]
        private void Initialize()
        {
            var canvas = _globalCanvasService.GetCanvas(Configs.canvasId);
            
            _tooltipsParent = new GameObject("TOOLTIPS", typeof(RectTransform)).GetComponent<RectTransform>();
            _tooltipsParent.SetParent(canvas.transform);
            _tooltipsParent.SetToExpanded();
            _tooltipsParent.localScale = Vector3.one;
        }


        public TooltipGroup SpawnTooltip(RectTransform target, ITooltipInfo[] tooltipInfos, bool attach = false) {
            var result = _instantiator.InstantiatePrefabForComponent<TooltipGroup>(Configs.tooltipGroupPrefab, _tooltipsParent);
            result.MoveTo(target, attach);
            result.Show(tooltipInfos);
            
            _tooltipsParent.SetAsLastSibling();

            return result;
        }
    }

}
