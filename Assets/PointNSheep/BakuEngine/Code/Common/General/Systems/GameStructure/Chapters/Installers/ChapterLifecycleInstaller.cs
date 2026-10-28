using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.GameStructure.Chapters
{
	//Session Context
	public class ChapterLifecycleInstaller : Installer
	{
		public override void InstallBindings()
		{
			Debug.Log("Installing Chapter Flow");
			Container.DeclareSignal<ChapterStartedEvent>();
			Container.DeclareSignal<ChapterStartRequestedEvent>();
			Container.DeclareSignal<ChapterCompleteEvent>();
			Container.DeclareSignal<ChapterUnlockedEvent>();
			Container.DeclareSignal<ChapterDeadEndEvent>();
			Container.Bind<ChapterProgressionRunner>().AsSingle().NonLazy();
		}
	}
}