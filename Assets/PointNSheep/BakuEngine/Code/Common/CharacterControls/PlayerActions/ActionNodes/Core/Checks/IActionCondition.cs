namespace PointNSheep.BakuEngine.CharacterControls.Core
{
    public interface IActionCondition
    {
        bool Check(ActionContext context);
        void OnActionTriggered(ActionContext context);
    }

}