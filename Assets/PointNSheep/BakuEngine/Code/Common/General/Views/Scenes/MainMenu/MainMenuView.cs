using PointNSheep.BakuEngine.UI;
using PointNSheep.BakuEngine.UI.MVC;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using UnityEngine.UI;

namespace PointNSheep.BakuEngine.Views.MainMenu
{
	public class MainMenuView : MonoBehaviour, IView
	{
		public Button playDesktopButton;
		public Button settingsButton;
		public Button exitDesktopButton;
		public LocalizedConfirmationTextPreset exitConfirmation;
		private CanvasGroup _cg;

		private void Awake()
		{
			_cg = gameObject.GetOrAddComponent<CanvasGroup>();
		}

		public void DisableInput()
		{
			_cg.interactable = false;
		}
	}
}