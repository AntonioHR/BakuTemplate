using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls.IPlayer
{
	public class PlayerComponents : MonoBehaviour, IPlayerComponents
	{
		public PlayerMover mover;
		public PlayerComboActionsController comboActionsControl;

		public PlayerMover Mover => mover;
		public PlayerComboActionsController ComboActionsControl => comboActionsControl;
	}
}