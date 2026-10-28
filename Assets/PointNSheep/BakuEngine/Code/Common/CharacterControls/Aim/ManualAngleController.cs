using System;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls
{
	public class ManualAngleController : MonoBehaviour
	{
		[Range(0, 360)]
		public float target;

		private Observable<float> _angle = new();
		private IAngleControllable[] _controllables;

		private void Start()
		{
			_controllables = GetComponentsInChildren<IAngleControllable>();
		}

		private void Update()
		{
			if (_angle.SetValue(target))
			{
				foreach (var c in _controllables)
				{
					c.SetAngle(_angle.Value);
				}
			}
		}
	}
}