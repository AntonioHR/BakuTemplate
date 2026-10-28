using System;
using System.Linq;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using UnityEngine.InputSystem;
using Zenject;

namespace PointNSheep.BakuEngine.Input
{
	public class ActionMapToggle : BakuToggleBase
	{
		[Dropdown(nameof(GetActionMapOptions))]
		public string actionMapName;
		[Inject]
		private ActionMapSwitcher _switcher;

		protected override void Refresh(bool value)
		{
			if (value)
			{
				_switcher.PushActionMap(actionMapName);
			}
			else
			{
				_switcher.PopActionMap();
			}
		}

		private static string[] GetActionMapOptions()
		{
			return InputSystem.actions.actionMaps.Select(am => am.name).ToArray();
		}
	}
}