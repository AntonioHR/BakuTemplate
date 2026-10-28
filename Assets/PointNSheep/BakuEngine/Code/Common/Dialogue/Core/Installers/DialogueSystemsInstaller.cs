using PointNSheep.Common.Dialogue;
using UnityEngine;
using Yarn.Unity;
using Zenject;

namespace PointNSheep.BakuEngine.Dialogue.Installers
{
	//Installed in Session Context
	[CreateAssetMenu(menuName = "BakuEngine/Installers/Dialogue/Session Systems")]
	public class DialogueSystemsInstaller : ScriptableObjectInstaller
	{
		public VariableStorageBehaviour variableStoragePrefab;
		public YarnProject project;
		public override void InstallBindings()
		{
			Container.Bind<VariableStorageBehaviour>()
				.FromComponentInNewPrefab(variableStoragePrefab)
				.UnderTransformGroup("Dialogue")
				.WhenInjectedInto<YarnMemoryService>();
			Container.Bind<YarnProject>().FromInstance(project);
		}
	}
}