using PointNSheep.BakuEngine.ComponentToggles;
using PointNSheep.BakuEngine.Debugging;
using Zenject;

namespace PointNSheep.BakuEngine.CharacterControls.IPlayer
{
	public class PlayerCapabilities : IPlayerCapabilities
	{
		public BlockGate GeneralControl { get; } = new();
		public BlockGate MovementControl { get; } = new();
		public BlockGate ActionsControl { get; } = new();

		[Inject]
		private void Init()
		{
			//Setup Hierarchy
			GeneralControl.AddChild(ActionsControl);
			GeneralControl.AddChild(MovementControl);
			PnSDebugging.Log($"Initialized Player Capabilities");
		}
	}
}