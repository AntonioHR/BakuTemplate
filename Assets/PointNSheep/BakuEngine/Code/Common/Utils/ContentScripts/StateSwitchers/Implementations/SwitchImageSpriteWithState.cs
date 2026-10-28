using System;
using UnityEngine;
using UnityEngine.UI;

namespace PointNSheep.BakuEngine.Utils
{
	[Serializable]
	public class SwitchImageSpriteWithState : StateEffect<SwitchImageSpriteWithState.Data>
	{
		public Image target;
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