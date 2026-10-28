using System;
using System.Collections.Generic;
using UnityEngine;

namespace PointNSheep.BakuEngine.Utils
{
	public abstract class StateSwitcher<T> : MonoBehaviour where T : Enum
	{
		private T _state;
		[SerializeReference]
		public List<StateEffectBase> effects = new List<StateEffectBase>();
		
		public T State => _state;
		
		public void SetState(T state)
		{
			this._state = state;
			effects.ForEach(e => e.Refresh(state));
		}
	}
}