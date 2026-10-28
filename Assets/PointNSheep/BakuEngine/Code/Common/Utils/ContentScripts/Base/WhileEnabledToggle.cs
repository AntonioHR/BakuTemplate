using UnityEngine;

namespace PointNSheep.BakuEngine.Utils
{
	public abstract class WhileEnabledToggle : MonoBehaviour
	{
		private bool? _state;
		private bool HasValue => _state != null;

		private void Start()
		{
			Initialize();
			SetValue(true);
		}

		protected virtual void Initialize()
		{
		}

		private void OnEnable()
		{
			if(HasValue)
				SetValue(true);
		}

		private void OnDisable()
		{
			if(HasValue)
				SetValue(false);
		}

		private void OnDestroy()
		{
			if(HasValue)
				SetValue(false);
		}

		private void SetValue(bool value)
		{
			if(value != _state)
			{
				_state = value;
				ApplyValue(value);
			}
		}
		protected abstract void ApplyValue(bool value);
	}
}