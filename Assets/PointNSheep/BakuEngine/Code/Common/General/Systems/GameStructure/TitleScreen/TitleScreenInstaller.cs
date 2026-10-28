using System;
using PointNSheep.BakuEngine.SceneLoading;
using Zenject;

namespace PointNSheep.BakuEngine.GameStructure.TitleScreen
{
	public class TitleScreenInstaller : MonoInstaller
	{
		public override void InstallBindings()
		{
			Container.Bind<TitleScreenExit>().AsSingle();
		}
	}
}