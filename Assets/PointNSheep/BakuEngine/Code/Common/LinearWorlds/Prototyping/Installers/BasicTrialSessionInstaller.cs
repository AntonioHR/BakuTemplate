using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.GameStructure.Chapters;
using Zenject;

namespace PointNSheep.BakuEngine.LinearWorlds
{
	public class BasicTrialSessionInstaller : MonoInstaller
	{
		public List<BasicTrialChapterAsset> chapterAssets;

		public override void InstallBindings()
		{
			Container.Install<LinearWorldSessionInstaller>();
			var chapters = chapterAssets.Select(c=>c.chapterDefinition).ToList();
			Container.BindInterfacesAndSelfTo<IEnumerable<BasicRoomTrialChapterDefinition>>().FromInstance(chapters).AsSingle();
			Container.Bind<IEnumerable<IChapterDefinition>>().FromResolveGetter<IEnumerable<BasicRoomTrialChapterDefinition>>(cs=>cs);
		}
	}
}