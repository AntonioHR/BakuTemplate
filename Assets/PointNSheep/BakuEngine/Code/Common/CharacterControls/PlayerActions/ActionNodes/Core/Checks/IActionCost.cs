namespace PointNSheep.BakuEngine.CharacterControls.Core
{
    public interface IActionCost
    {
        bool CanCollect(ActionContext context);
        void Collect(ActionContext context);
    }
}