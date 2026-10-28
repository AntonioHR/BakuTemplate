using System;
using System.Threading;
using DG.Tweening;
using PointNSheep.Common.Dialogue;
using UnityEngine;
using UnityEngine.UI;
using Yarn.Unity;

namespace PointNSheep.BakuEngine.Dialogue.Core.UI.DialoguePresenters
{
	public class SpeechBubbleResize : SpeechBubbleOperation
	{
		private readonly SpeechBubbleFrame _f;
		private readonly SpeechBubbleAnimationParams _p;
		private Vector2 _startSize;
		private readonly Action _textResizeCallback;

		public SpeechBubbleResize(SpeechBubbleFrame f, SpeechBubbleAnimationParams p, Action textResizeCallback,
			CancellationToken cancellationToken) :
			base(cancellationToken, SpeechBubble.State.Resizing, SpeechBubble.State.Open)
		{
			_f = f;
			_p = p;
			_textResizeCallback = textResizeCallback;
		}

		protected override async YarnTask BuildTask(CancellationToken cancellationToken)
		{
			_startSize = _f.innerBoxRect.sizeDelta;
			_f.rectTransform.localScale = Vector3.one;
            
			SetAutoScaling(false);
			await Awaitable.EndOfFrameAsync(cancellationToken);
			_textResizeCallback.Invoke();
			SetAutoScaling(true);
			LayoutRebuilder.ForceRebuildLayoutImmediate(_f.rectTransform);
			SetAutoScaling(false);
			

			await BuildTween().AwaitWithCancellationToken(cancellationToken);
			
			SetAutoScaling(true);
		}

		private Tween BuildTween()
		{
			Vector2 endSize = _f.innerBoxRect.sizeDelta;
			endSize.x = Mathf.Max(endSize.x, _p.minTextWidth);
			float delta = Mathf.Abs(endSize.x - _startSize.x);
			float time = Mathf.InverseLerp(0, _p.scaleInRefSize, delta) * _p.scaleInTime;
			var tween = _f.innerBoxRect.DOSizeDelta(endSize, time).From(_startSize);
			return tween;
		}

		private void SetAutoScaling(bool value)
		{
			_f.textLayoutGroup.enabled = value;
			_f.sizeFitter.enabled = value;
			_f.layoutGroup.enabled = value;
			_f.layoutGroup.childControlWidth = value;
		}
	}
}