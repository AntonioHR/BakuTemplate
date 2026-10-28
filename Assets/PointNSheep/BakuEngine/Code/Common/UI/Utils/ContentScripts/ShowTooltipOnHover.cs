using System;
using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.UI.SelectionGroup;
using PointNSheep.BakuEngine.UI.Tooltips;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using UnityEngine.EventSystems;
using Zenject;

namespace PointNSheep.BakuEngine.UI {
    public class ShowTooltipOnHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
    {

        public RectTransform tooltipTargetOverride;
        public bool attachTooltip = true;
        public bool applyOnSelect = false;
        [SerializeReference] public ITooltipInfo[] tooltipInfos;

        [Inject]
        private TooltipSpawner _tooltipSpawner;
        private TooltipGroup _tooltipGroup;
        private RectTransform _tooltipTarget;

        private bool _hover;
        private bool _select;
        private bool _forceShow;
        private Observable<bool> _showTooltip;

        private void Start()
        {
            _tooltipTarget = tooltipTargetOverride != null ? tooltipTargetOverride : transform as RectTransform;
        }

        private void OnDestroy() {
            ClearTooltip();
        }

        public void SetForceShow(bool forceShow)
        {
            _forceShow = forceShow;
            Refresh();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            _hover = true;
            Refresh();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _hover = false;
            Refresh();
        }
        private void Refresh()
        {
            bool show = _hover || _forceShow || (_select && applyOnSelect);
            if (_showTooltip.SetValue(show))
            {
                if(show)
                    ShowTooltip();
                else
                {
                    ClearTooltip();
                }
            }
        }


        private void ShowTooltip()
        {
            _tooltipGroup = _tooltipSpawner.SpawnTooltip(_tooltipTarget, tooltipInfos, attach: attachTooltip);
        }

        private void ClearTooltip()
        {
            if (_tooltipGroup != null)
            {
                Destroy(_tooltipGroup.gameObject);
                _tooltipGroup = null;
            }
        }

        public void OnSelect(BaseEventData eventData)
        {
            _select = true;
            Refresh();
        }

        public void OnDeselect(BaseEventData eventData)
        {
            _select = false;
            Refresh();
        }
    }
}
