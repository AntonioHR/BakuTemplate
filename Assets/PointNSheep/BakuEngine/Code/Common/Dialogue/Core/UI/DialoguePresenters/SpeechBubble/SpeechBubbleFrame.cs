using UnityEngine;
using UnityEngine.UI;

namespace PointNSheep.BakuEngine.Dialogue.Core.UI.DialoguePresenters
{
	public class SpeechBubbleFrame : MonoBehaviour
	{
		public RectTransform rectTransform;
		public RectTransform innerBoxRect;
		public HorizontalLayoutGroup layoutGroup;
		public ContentSizeFitter sizeFitter;
		public Image mask;
		public VerticalLayoutGroup textLayoutGroup;

		public void SetAutoScaling(bool value)
		{
			textLayoutGroup.enabled = value;
			sizeFitter.enabled = value;
			layoutGroup.enabled = value;
			layoutGroup.childControlWidth = value;
		}
	}
}