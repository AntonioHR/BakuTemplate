namespace PointNSheep.BakuEngine.UI.SelectionGroup
{
    public interface ISelectionGroupNotifiable
    {
        void OnItemSelected(ISelectionElement selEl);
        void OnItemDeselected(ISelectionElement selEl);
    }

}