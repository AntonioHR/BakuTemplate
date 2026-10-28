using PointNSheep.BakuEngine.BakuVars;
using PointNSheep.Common.Dialogue;
using UnityEngine;
using Yarn.Unity;
using Zenject;

namespace PointNSheep.BakuEngine.Dialogue.Installers
{
	[CreateAssetMenu(menuName = "BakuEngine/Installers/Dialogue/Room Blurb Runner")]
	public class RoomBlurbRunnerInstaller : ScriptableObjectInstaller<RoomCutsceneRunnerInstaller>
	{
		public DialogueRunner runnerPrefab;

		public override void InstallBindings()
		{
			Container.Install<DialogueSceneCoreInstaller>();
			
			Container.BindInterfacesAndSelfTo<BlurbRunner>().FromSubContainerResolve().ByMethod(InstallBlurbRunner).AsTransient();
			

		}

		protected virtual void InstallBlurbRunner(DiContainer subContainer)
		{
			subContainer.BindInterfacesAndSelfTo<BlurbRunner>().AsSingle();
			
			subContainer.Bind<DialogueRunner>().FromComponentInNewPrefab(runnerPrefab)
				.UnderTransformGroup("Dialogue Runners")
				.AsSingle();
			subContainer.Bind<IDialogueBox>()
				.FromResolveGetter<DialogueRunner>(r => r.GetComponentInChildren<IDialogueBox>());
			subContainer.BindInterfacesAndSelfTo<DialogueBoxCommandsRunner>().AsSingle().NonLazy();
		}
	}
}