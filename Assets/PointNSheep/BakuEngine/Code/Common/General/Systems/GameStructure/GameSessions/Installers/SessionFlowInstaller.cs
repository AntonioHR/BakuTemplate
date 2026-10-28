using PointNSheep.BakuEngine.GameStructure.GameSessions.Data;
using Zenject;

namespace PointNSheep.BakuEngine.GameStructure.GameSessions.Installers
{
	//Session Context
	public class SessionFlowInstaller : Installer
	{

		public override void InstallBindings()
		{
			Container.Bind<SessionFlowManager>().AsSingle().NonLazy();
		}
	}
}