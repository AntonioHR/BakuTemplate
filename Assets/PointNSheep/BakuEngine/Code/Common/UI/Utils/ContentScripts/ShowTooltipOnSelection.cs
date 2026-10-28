using System;
using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.UI.SelectionGroup;
using PointNSheep.BakuEngine.UI.Tooltips;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.UI {
    [RequireComponent(typeof(SelectionGroup.SelectionGroup))]
    public class ShowTooltipOnSelection : MonoBehaviour {
        
        public bool attachTooltip = true;
        public List<string> excludeTags;

        [Inject]
        private TooltipSpawner _tooltipSpawner;
        private TooltipGroup _tooltipGroup;
        private SelectionGroup.SelectionGroup _selectionGroup;
        private void Start() {
            _selectionGroup = GetComponent<SelectionGroup.SelectionGroup>();
            _selectionGroup.SelectionChanged += Refresh;
            Refresh(_selectionGroup.Selection);
        }
        private void Refresh(ISelectionElement newElement) {
            var asDisplayable = newElement as ITooltipTarget;
            if (asDisplayable == null) {
                if (newElement is ISource<ITooltipTarget> source)
                    asDisplayable = source.GetTarget();
                
            }
            
            if (asDisplayable == null) {
                if (_tooltipGroup != null) {
                    Destroy(_tooltipGroup.gameObject);
                    _tooltipGroup = null;
                }
            } else {
                if (_tooltipGroup == null) {
                    _tooltipGroup = _tooltipSpawner.SpawnTooltip(asDisplayable.rectTransform, FilterTooltipInfoFrom(asDisplayable), attach: attachTooltip);
                } else {
                    _tooltipGroup.MoveTo(asDisplayable.rectTransform, attachTooltip);
                    _tooltipGroup.Show(FilterTooltipInfoFrom(asDisplayable));
                }
            }
        }

        private ITooltipInfo[] FilterTooltipInfoFrom(ITooltipTarget tooltipTarget)
        {
            return tooltipTarget.GetTooltipInfos().Where(i => !i.Tags.Any(t => excludeTags.Contains(t))).ToArray();
        }

        private void OnDestroy() {
            if(_tooltipGroup!= null)
                Destroy(_tooltipGroup.gameObject);
        }
    }
}
