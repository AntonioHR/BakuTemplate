using DG.Tweening;

namespace PointNSheep.BakuEngine.Utils
{
	public abstract class BakuLerpToggleBase<T> : BakuToggleBase
	{
		public float transitionTime = 1;
		
		private Tween _tween;

		protected override void Init(bool state)
		{
			SetValue(GetTarget(startingState));
		}

		protected override void Refresh(bool value)
		{
			if (_tween != null && _tween.IsActive())
			{
				_tween.Kill();
			}

			_tween = BuildTween(GetTarget(value), transitionTime);
		}

		protected abstract Tweener BuildTween(T target, float duration);
		protected abstract void SetValue(T value);
		protected abstract T GetTarget(bool value);
	}
}