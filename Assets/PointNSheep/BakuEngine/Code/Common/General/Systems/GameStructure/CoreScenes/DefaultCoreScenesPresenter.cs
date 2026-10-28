using PointNSheep.BakuEngine.Fadeout;
using UnityEngine;

namespace PointNSheep.BakuEngine.GameStructure.CoreScenes
{
	public class DefaultCoreScenesPresenter : ICoreScenesTransitionPresenter
	{
		private readonly FadeOutOverlayService _fadeOut;

		public DefaultCoreScenesPresenter(FadeOutOverlayService fadeOut)
		{
			_fadeOut = fadeOut;
		}

		public async Awaitable PresentDefaultIn()
		{
			await _fadeOut.ShowOverlayAsync();
		}

		public async  Awaitable PresentDefaultOut()
		{
			await _fadeOut.HideOverlayAsync();
		}
	}
}