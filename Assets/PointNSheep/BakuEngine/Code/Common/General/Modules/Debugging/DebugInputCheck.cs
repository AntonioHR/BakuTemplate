using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PointNSheep.BakuEngine.Debugging
{
	[Serializable]
	public class DebugInputCheck
	{
		public InputAction input;
		private Action<InputAction.CallbackContext> _callback;

		public void Bind(Action callback, bool requireDebugBuild = true)
		{
			Debug.Assert(_callback == null);
			_callback = (_) =>
			{
				if(!requireDebugBuild || Debug.isDebugBuild)
					callback();
			};
			input.Enable();
			input.performed += _callback;
		}

		public void Unbind()
		{
			if(_callback == null)
				return;
			input.Disable();
			input.performed -= _callback;
			_callback = null;
		}
		
	}
}