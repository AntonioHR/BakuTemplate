using DG.Tweening;

namespace PointNSheep.BakuEngine.Utils
{
	public abstract class BakuSimpleLerpToggle<T> : BakuLerpToggleBase<T>
	{
		public T targetUp;
		public T targetDown;
		
		private Tween _tween;

		protected override T GetTarget(bool value)
		{
			return value ? targetUp : targetDown;
		}
	}
}