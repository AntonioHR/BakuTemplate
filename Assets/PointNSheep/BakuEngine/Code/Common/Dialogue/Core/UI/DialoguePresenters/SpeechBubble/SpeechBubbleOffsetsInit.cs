using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.Dialogue.Core.UI.DialoguePresenters
{
	public class SpeechBubbleOffsetsInit
	{
		private readonly RectTransform _pin;
		private readonly UIFollowObject _follow;

		public SpeechBubbleOffsetsInit(RectTransform pin, UIFollowObject follow)
		{
			this._pin = pin;
			this._follow = follow;
		}

		public void Init()
		{
			if (_pin != null)
			{
				_follow.offset += new Vector2(-_pin.anchoredPosition.x, _pin.rect.height);
			}
		}
	}
}