using System;
using System.Linq;
using UnityEngine;

namespace PointNSheep.BakuEngine.Utils
{
	[Serializable]
	public abstract class StateEffect<TStateData> : StateEffectBase
	{
		public TStateData[] stateData;

		public override void Refresh(Enum state)
		{
			int index = Convert.ToInt32(state);
			Refresh(stateData[index]);
		}
		public override void Populate<T>()
		{
			var values = (T[])Enum.GetValues(typeof(T));
			int maxValue = values.Max(v=>Convert.ToInt32((object)v));
			Debug.Assert(maxValue == values.Length - 1,
				$"Error with enum type {typeof(T).Name}. Enum type must not use value higher than length");
			Debug.Assert(!values.Any(v => Convert.ToInt32(v) < 0));
			if (stateData == null)
			{
				stateData = new TStateData[maxValue + 1];
			} else if (stateData.Length != maxValue + 1)
			{
				Array.Resize(ref stateData, maxValue + 1);
			}
		}
		public abstract void Refresh(TStateData data);

	}
}