using Zenject;

namespace PointNSheep.BakuEngine.GameStructure.Chapters
{
	//This installs the context of each chapter
	public class ChapterContextInstaller : MonoInstaller
	{
		public override void InstallBindings()
		{
			Container.Bind<ChapterStartTrigger>().AsSingle().NonLazy();
			Container.BindInterfacesAndSelfTo<ChapterSystemsInitializer>().AsSingle().NonLazy();
			Container.BindInterfacesAndSelfTo<ChapterRoomsDataProvider>().AsSingle();
		}
	}
}