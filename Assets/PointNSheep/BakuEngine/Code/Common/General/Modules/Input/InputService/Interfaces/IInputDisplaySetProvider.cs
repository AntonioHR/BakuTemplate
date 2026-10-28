namespace PointNSheep.BakuEngine.Input
{
	public interface IInputDisplaySetProvider
	{
		InputActionsDisplaySetBase ActiveInputDisplaySet { get; }
		InputActionsDisplaySetBase GetInputDisplaySet(ControlSchemeId controlSchemeId);
	}
}