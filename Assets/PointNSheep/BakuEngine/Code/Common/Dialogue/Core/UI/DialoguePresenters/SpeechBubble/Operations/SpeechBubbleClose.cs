using System.Threading;
using DG.Tweening;
using PointNSheep.Common.Dialogue;
using UnityEngine;
using Yarn.Unity;

namespace PointNSheep.BakuEngine.Dialogue.Core.UI.DialoguePresenters
{
	public class SpeechBubbleClose : SpeechBubbleOperation
	{
		private readonly SpeechBubbleAnimationParams _p;
		private readonly SpeechBubbleFrame _f;
		
		private float _time;
		private Vector2 _startSize;
		private Vector2 _endSize;
		private Sequence _seq;
		private readonly CancellationTokenSource _cancellationSource;

		public SpeechBubbleClose(SpeechBubbleFrame f, SpeechBubbleAnimationParams p, CancellationToken cancellationToken):
			base(cancellationToken, SpeechBubble.State.Closing, SpeechBubble.State.Closed)
		{
			_p = p;
			_f = f;
		}

		protected override async YarnTask BuildTask(CancellationToken cancellationToken)
		{
			await BuildTween().AwaitWithCancellationToken(cancellationToken, alwaysComplete:false).SuppressCancellationThrow();
		}

		private Tween BuildTween()
		{
			return _f.transform.DOScale(0, _p.shrinkTime);
		}
	}
}