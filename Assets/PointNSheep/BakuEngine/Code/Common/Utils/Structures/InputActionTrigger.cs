using System;
using UnityEngine.InputSystem;

namespace PointNSheep.BakuEngine.Utils
{
	public class InputActionTrigger : IDisposable
	{
		private readonly Action<InputAction.CallbackContext> _callback;
		private readonly InputActionReference[] _actionRefs;

		public InputActionTrigger(Action<InputAction.CallbackContext> callback, params InputActionReference[] actionRefs)
		{
			_callback = callback;
			_actionRefs = actionRefs;
			Init();
		}

		private void Init()
		{
			foreach (var input in _actionRefs)
			{
				input.action.Enable();
				input.action.performed += _callback;
			}
		}


		public void Dispose()
		{
			foreach (var input in _actionRefs)
			{
				input.action.Enable();
				input.action.performed -= _callback;
			}
		}
	}
}