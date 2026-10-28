using System;
using UnityEngine;
using UnityEngine.UI;

namespace PointNSheep.BakuEngine.Utils
{
	[Serializable]
	public class SwitchGraphicColorWithState : StateEffect<SwitchGraphicColorWithState.Data>
	{
		public Graphic target;
		[Serializable]
		public class Data
		{
			public Color color = Color.white;
		}

		public override void Refresh(Data data)
		{
			target.color = data.color;
		}
	}
}