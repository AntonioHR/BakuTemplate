using DG.Tweening;
using UnityEngine;

namespace PointNSheep.BakuEngine.Utils
{
	public class CanvasGroupFadeToggle : BakuToggleBase
	{
		public bool toggleInteraction = false;
		public bool toggleRaycastTarget = false;
		public float targetUpAlpha = 1;
		public float targetDownAlpha = 0;
		public float transition = .25f;
		private Tween _tween;
		private CanvasGroup _canvasGroup;

		protected override void Init(bool state)
		{
			_canvasGroup = GetComponent<CanvasGroup>();
			_canvasGroup.alpha = GetTarget(startingState);
		}

		protected override void Refresh(bool value)
		{
			if (_tween != null && _tween.IsActive())
			{
				_tween.Kill();
			}

			float target = GetTarget(value);
			_tween = _canvasGroup.DOFade(target, transition);
			bool shown = target >= .1f;
			if (toggleInteraction)
			{
				_canvasGroup.interactable = shown;
			}
			if (toggleRaycastTarget)
			{
				_canvasGroup.blocksRaycasts = shown;
			}
		}

		private float GetTarget(bool value)
		{
			return value ? targetUpAlpha : targetDownAlpha;
		}
	}
}
