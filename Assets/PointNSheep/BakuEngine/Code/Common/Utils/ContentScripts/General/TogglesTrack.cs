using System;
using TMPro;
using TriInspector;
using UnityEngine;

namespace PointNSheep.BakuEngine.Utils.General
{
	public class TogglesTrack : MonoBehaviour
	{
		public enum Mode { Cumulative, Single }
		public Mode mode =  Mode.Cumulative;
		//State 0 is none
		[ShowInInspector, ReadOnly]
		private int _state = 0;
		[SerializeReference] public IToggle[] toggles;

		private int MaxState => toggles.Length + 1;
		
		private void Awake()
		{
			SetState(0);
		}


		public void SetState(int index)
		{
			_state = index;
			for (int i = 0; i < toggles.Length; i++)
			{
				toggles[i].SetOn(Check(_state, i));
			}
		}


		[Button]
		public void Raise()
		{
			int next = (_state + 1) % MaxState;
			SetState(next);
		}

		[Button]
		public void Lower()
		{
			int prev = (_state - 1 + MaxState) % MaxState;
			SetState(prev);
		}

		private bool Check(int state, int index)
		{
			switch (mode)
			{
				case Mode.Cumulative:
					return state > index;
				case Mode.Single:
					return state - 1 == index;
				default:
					throw new ArgumentOutOfRangeException();
			}
		}
	}
}