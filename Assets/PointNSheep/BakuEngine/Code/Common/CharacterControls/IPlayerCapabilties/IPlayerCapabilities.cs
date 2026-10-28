using PointNSheep.BakuEngine.ComponentToggles;
using PointNSheep.BakuEngine.Utils;
using UnityEngine.InputSystem;

namespace PointNSheep.BakuEngine.CharacterControls.IPlayer
{
	public interface IPlayerCapabilities
	{
		BlockGate GeneralControl { get; }
		BlockGate MovementControl { get; }
		BlockGate ActionsControl { get; }
	}
}