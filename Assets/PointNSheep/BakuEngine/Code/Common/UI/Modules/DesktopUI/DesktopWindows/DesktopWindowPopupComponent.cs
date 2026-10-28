using PointNSheep.BakuEngine.GameStructure.Registries;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.UI.DesktopUI
{
	[RequireComponent(typeof(PopupView))]
	public class DesktopWindowPopupComponent : MonoBehaviour, IDesktopWindow
	{
		[InjectOptional]
		private ISingleRegistry<IDesktopWindow> _registry;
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

		public void Close()
		{
			_popupView.CloseNoEffects();
		}

		T IDesktopWindow.GetComponent<T>()
		{
			return GetComponent<T>();
		}
	}
}