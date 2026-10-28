using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls.IPlayer
{
	public interface IPlayerComponents
	{
		PlayerMover Mover { get; }
		PlayerComboActionsController ComboActionsControl { get; }
		IEnumerable<Behaviour> ActionBehaviours => Enumerable.Empty<Behaviour>();
	}
}