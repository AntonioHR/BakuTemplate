using System;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.UI.SelectionGroup
{
    public class SelectionGroup : MonoBehaviour, ISelectionProvider, ISelectionGroupNotifiable
    {
        public ISelectionElement Selection { get; private set; }

        public event Action<ISelectionElement> SelectionChanged;
        [SerializeReference]
        private IBehaviour<SelectionGroup>[] behaviours;
        private void Start() {
            behaviours.InitBehaviours(this);
        }

        public void OnItemSelected(ISelectionElement selEl)
        {
            var prev = Selection;
            Selection = selEl;
            
            if(prev != null)
                prev.OnDeSelected(prev);
            if (selEl != null)
                selEl.OnSelected(selEl);
            
            SelectionChanged?.Invoke(selEl);
        }
        public void OnItemDeselected(ISelectionElement selEl) {
            if (Selection == selEl) {
                
                OnItemSelected(null);
            }
        }
    }
}