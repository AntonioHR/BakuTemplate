using PointNSheep.BakuEngine.CharacterControls.IPlayer;
using PointNSheep.BakuEngine.ComponentToggles;
using Zenject;

namespace PointNSheep.BakuEngine.CharacterControls
{
	public class PlayerAimCapabilities
	{
		public BlockGate ShowAimCursor { get; } = new();
		
		private readonly IPlayerCapabilities _playerCapabilities;

		public PlayerAimCapabilities(IPlayerCapabilities playerCapabilities)
		{
			_playerCapabilities = playerCapabilities;
		}

		[Inject]
		private void Init()
		{
			_playerCapabilities.ActionsControl.AddChild(ShowAimCursor);
		}
	}
}