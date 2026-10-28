using System;
using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.Debugging;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Users;
using Zenject;

namespace PointNSheep.BakuEngine.Input
{
	public class ActionMapSwitcher : IDisposable
	{
		public event Action<InputActionMap> ActionMapChanged;
		private string _startingActionMap;
		private InputServiceConfigs _configs;
		private Observable<InputActionMap> _activeMap;
		private readonly Stack<InputActionMap> _mapStack = new Stack<InputActionMap>();

		[Inject]
		private void Config(InputServiceConfigs configs)
		{
			_startingActionMap = configs.startingActionMap;
		}

		public InputActionMap ActionMap => _activeMap.Value;

		//Public Methods
		public void PushActionMap(string id)
		{
			var map = InputSystem.actions.actionMaps.FirstOrDefault(m => m.name == id);
			if (map == null)
			{
				PnSDebugging.LogError($"No action map found with Id {id}");
			}
			else
			{
				PushActionMap(map);
			}
		}
		public void PopActionMap()
		{
			if (_mapStack.Count > 0)
			{
				_mapStack.Pop();
			}

			Refresh();
		}
		public void PushActionMap(InputActionMap map)
		{
			_mapStack.Push(map);
			Refresh();
		}
		//Lifecycle
		[Inject]
		private void Init()
		{
			PnSDebugging.Log("Initializing", category:nameof(ActionMapSwitcher));
			_activeMap.AddListener(ActiveMap_Changed);
			foreach (var map in InputSystem.actions.actionMaps)
			{
				map.Disable();
			}
			PushActionMap(_startingActionMap);
		}
		public void Dispose()
		{
			_activeMap.RemoveListener(ActiveMap_Changed);
		}
		//Helpers Methods
		private void Refresh()
		{
			_activeMap.Value = _mapStack.Count > 0 ? _mapStack.Peek() : null;
		}
		//Listeners
		private void ActiveMap_Changed(InputActionMap previousValue, InputActionMap newValue)
		{
			PnSDebugging.Log($"Action Map changed from {previousValue?.name} to {newValue?.name}", color:Color.softRed, category:"Input");
			previousValue?.Disable();
			newValue?.Enable();

			ActionMapChanged?.Invoke(newValue);
		}

	}
}