using System;
using UnityEngine;

namespace PointNSheep.BakuEngine.Utils
{
	[Serializable]
	public class SpriteRendererColorToggle : IToggle {
		public SpriteRenderer[] targets;
		public Color upColor = Color.white;
		public Color downColor = Color.white;
		public void SetOn(bool value) {
			foreach (var t in targets) {
				t.color = value ? upColor : downColor;
			}
		}
	}
}