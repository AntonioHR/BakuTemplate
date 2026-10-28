namespace PointNSheep.BakuEngine.CharacterControls.Core
{
    public interface IActionTrigger
    {
        bool Check(ActionContext context);
        void OnTriggered(ActionContext context);
    }
}