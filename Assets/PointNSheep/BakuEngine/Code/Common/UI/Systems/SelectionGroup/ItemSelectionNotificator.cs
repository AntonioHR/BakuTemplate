using PointNSheep.BakuEngine.UI.SelectionEffects;

namespace PointNSheep.BakuEngine.UI.SelectionGroup
{
    public class ItemSelectionNotificator : SelectionEffect
    {
        private ISelectionElement selEl;
        private SelectionGroup owner;

        protected override void OnAwake()
        {
            selEl = GetComponent<ISelectionElement>();
            owner = GetComponentInParent<SelectionGroup>();
        }
        protected override void OnApply(bool selected)
        {
            if(selected)
            {
                owner.OnItemSelected(selEl);
            } else {
                owner.OnItemDeselected(selEl);
            }
        }
    }
}