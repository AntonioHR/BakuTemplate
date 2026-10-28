using PointNSheep.BakuEngine.GameStructure.Registries;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.UI.DesktopUI
{
	[RequireComponent(typeof(PopupView))]
	public class DesktopDialogPopupComponent : MonoBehaviour, IDesktopDialogBox
	{
		[InjectOptional]
		private ISingleRegistry<IDesktopDialogBox> _registry;
		private PopupView _popupView;

		private void Awake()
		{
			_popupView = GetComponent<PopupView>();
		}

		[Inject]
		private void Init()
		{
			if (_registry != null)
			{
				_registry.Register(this);
			}
			else
			{
				enabled = false;
			}
		}

		private void OnDestroy()
		{
			if(_registry != null)
				_registry.Unregister(this);
		}

		T IDesktopDialogBox.GetComponent<T>()
		{
			return GetComponent<T>();
		}
	}
}