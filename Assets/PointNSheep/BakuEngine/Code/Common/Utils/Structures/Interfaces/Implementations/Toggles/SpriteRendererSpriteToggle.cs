using System;
using UnityEngine;

namespace PointNSheep.BakuEngine.Utils
{
	[Serializable]
	public class SpriteRendererSpriteToggle : IToggle {
		public SpriteRenderer[] targets;
		public Sprite upSprite;
		public Sprite downSprite;
		public void SetOn(bool value) {
			foreach (var t in targets) {
				t.sprite = value ? upSprite : downSprite;
			}
		}
	}
}