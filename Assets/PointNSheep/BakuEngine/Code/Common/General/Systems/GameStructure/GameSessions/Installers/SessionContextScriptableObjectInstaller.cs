	using PointNSheep.BakuEngine.Core.Persistence.Installers;
using PointNSheep.BakuEngine.GameStructure.GameSessions.Data;
using PointNSheep.BakuEngine.Installers;
using TriInspector;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.GameStructure.GameSessions.Installers
{
	//Session Context
	[CreateAssetMenu(menuName = "BakuEngine/Installers/Session Context Installer")]
	public class SessionContextScriptableObjectInstaller : ScriptableObjectInstaller
	{
		public override void InstallBindings()
		{
			Debug.Log("Installing Session Context");
			Container.BindSessionServices();
			Container.BindSessionParametersAndSaveData();
			Container.Install<PersistenceSessionInstaller>();
			Container.Install<SessionFlowInstaller>();
		}
	}
}