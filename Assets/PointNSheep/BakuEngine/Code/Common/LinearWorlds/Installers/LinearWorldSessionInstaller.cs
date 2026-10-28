using PointNSheep.BakuEngine.GameStructure.Chapters;
using Zenject;

namespace PointNSheep.BakuEngine.LinearWorlds
{
	public class LinearWorldSessionInstaller : Installer
	{
		public override void InstallBindings()
		{
			Container.Install<ChapterLifecycleInstaller>();
			Container.Bind<LinearWorldSessionFlow>().AsSingle().NonLazy();
		}
	}
}