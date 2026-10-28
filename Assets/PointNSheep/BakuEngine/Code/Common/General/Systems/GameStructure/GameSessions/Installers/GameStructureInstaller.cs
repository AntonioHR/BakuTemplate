using PointNSheep.BakuEngine.GameStructure.GameSessions.Events;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.GameStructure.GameSessions.Installers
{
	//To be installed in Project Scope
	public class GameStructureInstaller : Installer
	{
		public override void InstallBindings()
		{
			Container.DeclareSignal<SessionStartedEvent>();
			
			Container.Install<BootMarkersInstaller>();
		}
	}
}