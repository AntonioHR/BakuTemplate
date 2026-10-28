using PointNSheep.BakuEngine.GameStructure.Registries;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.UI.DesktopUI
{
	[RequireComponent(typeof(PopupView))]
	public class CloseWithDesktopWindowChange : MonoBehaviour
	{
		[Inject]
		private ISingleRegistry<IDesktopWindow> _registry;
		private PopupView _popupView;

		private void Awake()
		{
			_popupView = GetComponent<PopupView>();
		}

		[Inject]
		private void Init()
		{
			_registry.CurrentChanged += OnChanged;
		}

		private void OnChanged(IDesktopWindow obj)
		{
			Close();
		}

		private void OnDestroy()
		{
			_registry.CurrentChanged -= OnChanged;
		}

		public void Close()
		{
			_popupView.Close();
		}
	}
}