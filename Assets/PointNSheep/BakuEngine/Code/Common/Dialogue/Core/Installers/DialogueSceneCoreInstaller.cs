using PointNSheep.Common.Dialogue;
using Zenject;

namespace PointNSheep.BakuEngine.Dialogue.Installers
{
	public class DialogueSceneCoreInstaller : Installer
	{
		private class Token
		{
		}

		public override void InstallBindings()
		{
			if (Container.HasBinding<Token>())
				return;

			Container.Bind<Token>().AsSingle();
			
			Container.BindInterfacesAndSelfTo<DialogueRunnerInitializer>().AsSingle();
			Container.BindInterfacesAndSelfTo<DialogueObjectRepository>().AsSingle();
			Container.BindInterfacesAndSelfTo<CharacterAllocationHandler>().AsSingle();
			Container.BindInterfacesAndSelfTo<ClearOnceVarsOnDispose>().AsSingle().NonLazy();
		}
	}
}