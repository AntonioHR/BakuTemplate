using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace PointNSheep.BakuEngine.Debugging
{
	public class DebugTrigger : MonoBehaviour
	{
		public bool worksOnReleaseBuild = false;
		public UnityEvent effect;
		[TriInspector.InlineProperty]
		public DebugInputCheck check;

		private bool _started;

		private void Start()
		{
			_started = true;
			check.Bind(effect.Invoke);
		}

		private void OnEnable()
		{
			if(_started)
				check.Bind(effect.Invoke);
		}

		private void OnDisable()
		{
			check.Unbind();
		}

		private void OnDestroy()
		{
			check.Unbind();
		}
	}
}