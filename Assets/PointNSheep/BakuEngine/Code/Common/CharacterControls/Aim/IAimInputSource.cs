using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls
{
	public interface IAimInputSource
	{
		Vector2 Direction { get; }
		Vector2 AimVector { get; }
	}
}