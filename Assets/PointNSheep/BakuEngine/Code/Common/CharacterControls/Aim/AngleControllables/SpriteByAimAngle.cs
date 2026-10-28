using System;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls
{
	public class SpriteByAimAngle : AngleControllableBehaviour {
		public SpriteRenderer sr;
		public Sprite[] sprites;
		public float offset = 90;
		public override void SetAngle(float value)
		{
			var setup = GetSetup(value);
			sr.sprite = setup;
		}

		private Sprite GetSetup(float value)
		{
			int index = Mathf.RoundToInt((value + offset) / 360 * sprites.Length);
			if (index < 0)
				index = sprites.Length + (index % sprites.Length);
			return sprites[index % sprites.Length];
		}
	}
}