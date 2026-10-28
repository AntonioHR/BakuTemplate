using System.Threading;
using DG.Tweening;
using PointNSheep.BakuEngine.Utils;
using PointNSheep.Common.Dialogue;
using UnityEngine;
using UnityEngine.UI;
using Yarn.Unity;

namespace PointNSheep.BakuEngine.Dialogue.Core.UI.DialoguePresenters
{
	public class SpeechBubbleOpen : SpeechBubbleOperation
	{
		private readonly SpeechBubbleAnimationParams _p;
		private readonly SpeechBubbleFrame _f;
		
		private float _time;
		private Vector2 _startSize;
		private Vector2 _endSize;
		private Sequence _seq;

		public SpeechBubbleOpen(SpeechBubbleFrame f, SpeechBubbleAnimationParams p, CancellationToken cancellationToken):
			base(cancellationToken, SpeechBubble.State.Opening, SpeechBubble.State.Open)
		{
			_p = p;
			_f = f;
		}

		protected override async YarnTask BuildTask(CancellationToken cancellationToken)
		{
			
			CalculateSizes();
			SetInitialState();

			_seq = DOTween.Sequence();
			_seq.Append(_f.mask.DOFillAmount(1, _p.maskInTime).From(0));
			_seq.Append(_f.innerBoxRect.DOSizeDelta(_endSize, _time).From(_startSize));
			await _seq.AwaitWithCancellationToken(cancellationToken);

			SetFinalState();
		}
		
		private void CalculateSizes()
		{
			_f.layoutGroup.childControlWidth = true;
			LayoutRebuilder.ForceRebuildLayoutImmediate(_f.rectTransform);
			
			_endSize = _f.innerBoxRect.sizeDelta;
			_endSize.x = Mathf.Max(_endSize.x, _p.minTextWidth);
			_startSize = new Vector2(_p.scaleInWidth, _p.scaleInHeight);
			float delta = (_endSize - _startSize).magnitude;
			_time = Mathf.InverseLerp(0, _p.scaleInRefSize, delta) * _p.scaleInTime;
		}
		private void SetInitialState()
		{
			float anchorPoint = _f.layoutGroup.childAlignment.GetHorizontalAnchorPoint();

			_f.innerBoxRect.anchorMax = _f.innerBoxRect.anchorMax.WithX(anchorPoint);
			_f.innerBoxRect.anchorMin = _f.innerBoxRect.anchorMin.WithX(anchorPoint);
			_f.innerBoxRect.pivot = _f.innerBoxRect.pivot.WithX(anchorPoint);
			_f.innerBoxRect.anchoredPosition = _f.innerBoxRect.anchoredPosition.WithX(0);
			_f.rectTransform.localScale = Vector3.one;
		}
		private void SetFinalState()
		{
			_f.sizeFitter.enabled = true;
			_f.layoutGroup.enabled = true;
			LayoutRebuilder.ForceRebuildLayoutImmediate(_f.rectTransform);
		}
	}
}