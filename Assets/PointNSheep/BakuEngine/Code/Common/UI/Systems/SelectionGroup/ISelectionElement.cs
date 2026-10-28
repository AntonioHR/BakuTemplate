using UnityEngine;

namespace PointNSheep.BakuEngine.UI.SelectionGroup {
    public interface ISelectionElement {
        public GameObject gameObject { get; }

        void OnSelected(ISelectionElement selEl)
        {
        }
        void OnDeSelected(ISelectionElement selEl)
        {
        }
    }
}
