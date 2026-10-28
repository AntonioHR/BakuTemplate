using System;
using PointNSheep.BakuEngine.UI.Labels;
using PointNSheep.BakuEngine.UI.SelectionGroup;
using PointNSheep.BakuEngine.UI.Tooltips;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization.SmartFormat.Core.Extensions;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace PointNSheep.BakuEngine.UI
{
    [RequireComponent(typeof(GenericLabelSet))]
    public class ItemElement : MonoBehaviour, ITooltipTarget, ISelectionElement {
        public event Action TriggerRefreshed;
        [Tooltip("Optional")]
        public Button button;
        public RectTransform tooltipBoxOverride;
        private GenericLabelSet labelSet;
     
        public bool usePresetAction;
        [SerializeReference][ShowIf(nameof(usePresetAction))]
        private ITrigger presetClickResult;
        [SerializeReference]
        private IBehaviour<ItemElement>[] behaviours;

        [SerializeReference] private ITooltipInfo[] customTooltipInfo;
        
        private ITrigger clickResult;
        private RectTransform _rectTransform;

        public object Item { get; private set; }

        private void Awake() {
            labelSet = GetComponent<GenericLabelSet>();
            _rectTransform = GetComponent<RectTransform>();
            if(button != null)
                button.onClick.AddListener(OnClick);
            if (usePresetAction)
                SetAction(presetClickResult);
            behaviours.InitBehaviours(this);
        }
        public void SetAction(ITrigger action) {
            Debug.Assert(button != null);
            this.clickResult = action;
            TriggerRefreshed?.Invoke();
        }

        public void Setup(object item) {
            this.Item = item;
            Refresh();
        }

        public void Refresh()
        {
            labelSet.Refresh(Item);
        }
        
        private void OnClick()
        {
            clickResult?.Fire();
        }

        public class TriggerResultEvents : IBehaviour<ItemElement> {
            private ItemElement target;
            public UnityEvent successEvent;
            public UnityEvent failureEvent;

            public void Init(ItemElement el) {
                this.target = el;
                el.TriggerRefreshed += Refresh;
            }
            private void Refresh() {

                if (target.clickResult is IAttemptListenable asListenable) {
                    asListenable.AttemptComplete += OnAttemptComplete;
                }
            }
            private void OnAttemptComplete(bool success) {
                if (success) {
                    successEvent.Invoke();
                } else {
                    failureEvent.Invoke();;
                }
                
            }
        }

        public ITooltipInfo[] GetTooltipInfos() {
            if (Item is ISource<ITooltipInfo[]> t) {
                return t.GetTarget();
            }

            return customTooltipInfo;
        }
        public RectTransform rectTransform => tooltipBoxOverride != null ? tooltipBoxOverride : _rectTransform;
    }
}