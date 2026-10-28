namespace PointNSheep.BakuEngine.UI.Focus
{
    public class FocusChangeContextImpl
    {
        public bool GoingUp { get; set; }
        public bool GoingDown => !GoingUp;
        public FocusTarget From { get; set; }
        public FocusTarget To { get; set; }
    }
}