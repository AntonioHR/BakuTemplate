using System;
using UnityEngine;

namespace PointNSheep.BakuEngine.Utils
{
	[Serializable]
	public class SwitchSpriteWithState : StateEffect<SwitchSpriteWithState.Data>
	{
		public SpriteRenderer target;
		[Serializable]
		public class Data
		{
			public Sprite sprite;
		}

		public override void Refresh(Data data)
		{
			target.sprite = data.sprite;
		}
	}
}