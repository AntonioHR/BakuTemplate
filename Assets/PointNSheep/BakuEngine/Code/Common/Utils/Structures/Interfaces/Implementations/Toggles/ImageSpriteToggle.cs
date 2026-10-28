using System;
using UnityEngine;
using UnityEngine.UI;

namespace PointNSheep.BakuEngine.Utils
{
	[Serializable]
	public class ImageSpriteToggle : IToggle {
		public Image targets;
		public Sprite upSprite;
		public Sprite downSprite;
		public void SetOn(bool value) {
			targets.sprite = value ? upSprite : downSprite;
		}
	}
}