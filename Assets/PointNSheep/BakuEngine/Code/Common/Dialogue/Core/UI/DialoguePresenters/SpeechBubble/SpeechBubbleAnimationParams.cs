using UnityEngine;

namespace PointNSheep.BakuEngine.Dialogue.Core.UI.DialoguePresenters
{
	[CreateAssetMenu(menuName = "BakuEngine/Dialogue/Animation/Speech Bubble")]
	public class SpeechBubbleAnimationParams : ScriptableObject
	{
		public float minTextWidth = 100;
		public float maskInTime = .5f;
		public float scaleInTime = .5f;
		public float scaleInWidth = 20;
		public float scaleInHeight = 20;
		public float scaleInRefSize = 180;
		public float shrinkTime = .5f;
	}
}