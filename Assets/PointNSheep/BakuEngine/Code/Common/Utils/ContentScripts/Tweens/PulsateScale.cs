using DG.Tweening;

namespace PointNSheep.BakuEngine.Utils
{
	public class PulsateScale : TweenLoopBase
	{
		public float increase = .5f;
		public float period = 1;
		protected override Tween BuildTween()
		{
			return transform.DOScale(increase, period)
				.SetRelative();
		}
	}
}