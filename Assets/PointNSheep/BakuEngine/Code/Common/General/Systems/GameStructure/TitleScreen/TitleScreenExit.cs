using PointNSheep.BakuEngine.Fadeout;
using PointNSheep.BakuEngine.GameStructure.CoreScenes;

namespace PointNSheep.BakuEngine.GameStructure.TitleScreen
{
	public class TitleScreenExit
	{
		private CoreScenesService _coreScenes;

		public TitleScreenExit(CoreScenesService coreScenes, FadeOutOverlayService fadeout)
		{
			_coreScenes = coreScenes;
		}

		public void ContinueToMainMenu()
		{
			_coreScenes.LoadMainMenu().FireAndForget();
		}
	}
}