using PointNSheep.BakuEngine.Core;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PointNSheep.BakuEngine.UI.SelectionMonitor
{
	public class GlobalSelectionMonitor : MonoSingleton<GlobalSelectionMonitor>
	{
		protected override Mode InstanceMode => Mode.Scene;
		
		
		public System.Action<GameObject> SelectionChanged;
		private GameObject _lastSelected;

		private void Start()
		{
			_lastSelected = EventSystem.current?.currentSelectedGameObject;
		}

		private void Update()
		{
			if (EventSystem.current != null)
			{
				GameObject currentSelected = EventSystem.current.currentSelectedGameObject;
				if (currentSelected != _lastSelected)
				{
					_lastSelected = currentSelected;
					SelectionChanged?.Invoke(currentSelected);
				}
			}
		}

	}
}