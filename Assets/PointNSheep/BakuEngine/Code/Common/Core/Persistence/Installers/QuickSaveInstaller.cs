using PointNSheep.BakuEngine.Core.Persistence.QuickSave;
using PointNSheep.BakuEngine.GameStructure.GameSessions;
using PointNSheep.BakuEngine.GameStructure.GameSessions.Data;
using PointNSheep.BakuEngine.Utils;
using Zenject;

namespace PointNSheep.BakuEngine.Core.Persistence.Installers
{
	public class QuickSaveInstaller : Installer
	{
		public override void InstallBindings()
		{
			Container.BindInterfacesAndSelfTo<QuickSaveHandlesSource>().AsSingle();
		}
	}
}