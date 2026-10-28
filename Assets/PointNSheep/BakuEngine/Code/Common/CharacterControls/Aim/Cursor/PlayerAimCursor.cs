using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls
{
	public class PlayerAimCursor : MonoBehaviour
	{
		public UIFollowObject followObject;
		[SerializeReference]
		private IToggle[] validAimToggles;
		[SerializeReference]
		private IToggle[] shown;

		private Observable<bool> _validInput;
		private Observable<bool> _displayableInput;
		private void Awake()
		{
			validAimToggles.SetAllTo(false);
			shown.SetAllTo(false);
		}

		public void SetInputValid(bool value)
		{
			if(_validInput.SetValue(value))
				validAimToggles.SetAllTo(value);
		}

		public void SetInputDisplayable(bool worldPosValueDisplayable)
		{
			if (_displayableInput.SetValue(worldPosValueDisplayable))
			{
				shown.SetAllTo(worldPosValueDisplayable);
			}
		}
	}
}