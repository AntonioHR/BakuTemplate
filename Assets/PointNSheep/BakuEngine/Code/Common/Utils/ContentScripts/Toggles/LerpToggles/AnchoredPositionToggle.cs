using DG.Tweening;
using UnityEngine;

namespace PointNSheep.BakuEngine.Utils
{
	public class AnchoredPositionToggle : BakuSimpleLerpToggle<Vector2>
	{
		private RectTransform _rectTransform;

		protected override void Init(bool state)
		{
			_rectTransform = transform as RectTransform;
			base.Init(state);
		}

		protected override Tweener BuildTween(Vector2 target, float duration)
		{
			return _rectTransform.DOAnchorPos(target, duration);
		}

		protected override void SetValue(Vector2 value)
		{
			_rectTransform.anchoredPosition = value;
		}
	}
}