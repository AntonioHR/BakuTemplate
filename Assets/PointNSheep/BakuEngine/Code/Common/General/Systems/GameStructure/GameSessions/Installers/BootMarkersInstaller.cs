using PointNSheep.BakuEngine.Common.Core;
using PointNSheep.BakuEngine.Debugging;
using PointNSheep.BakuEngine.GameStructure.Chapters;
using PointNSheep.BakuEngine.GameStructure.CoreScenes;
using PointNSheep.BakuEngine.GameStructure.GameSessions.Data;
using PointNSheep.BakuEngine.GameStructure.GameSessions.InstallMarkers;
using PointNSheep.BakuEngine.SceneLoading;
using PointNSheep.BakuEngine.Utils;
using Zenject;

namespace PointNSheep.BakuEngine.GameStructure.GameSessions.Installers
{
	public class BootMarkersInstaller : Installer
	{
		public override void InstallBindings()
		{
			if (CheckRanFromSession())
			{
				PnSDebugging.Log($"Found Session Context Scene, marking as ran from session.", category: "BOOT",
					color: ColorUtils.PastelPurple);
				Container.BindInstance(new RanFromSessionMarker()).AsSingle();
			}

			if (CheckRanFromChapter())
			{
				PnSDebugging.Log($"Found Chapter Context Scene, marking as ran from chapter.", category: "BOOT",
					color: ColorUtils.PastelPurple);
				Container.BindInstance(new RanFromChapterMarker()).AsSingle();
			}

		}

		private bool CheckRanFromChapter()
		{
			var configs = BakuConfigs.FindByResource<ChapterFlowConfigs>();
			return SceneUtils.IsSceneActive(configs.chapterContextScene);
		}

		private bool CheckRanFromSession()
		{
			var configs = BakuConfigs.FindByResource<CoreScenesConfigs>();
			return SceneUtils.IsSceneActive(configs.sessionContextScene.Path);
		}
	}
}