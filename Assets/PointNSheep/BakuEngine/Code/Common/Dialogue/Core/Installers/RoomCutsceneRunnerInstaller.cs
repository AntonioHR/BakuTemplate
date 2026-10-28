using System;
using PointNSheep.BakuEngine.BakuVars;
using PointNSheep.Common.Dialogue;
using UnityEngine;
using Yarn.Unity;
using Zenject;

namespace PointNSheep.BakuEngine.Dialogue.Installers
{
	[CreateAssetMenu(menuName = "BakuEngine/Installers/Dialogue/Room Cutscene Runner")]
	public class RoomCutsceneRunnerInstaller : ScriptableObjectInstaller<RoomCutsceneRunnerInstaller>
	{
		public DialogueRunner runnerPrefab;
		public FlagVariable runningCutsceneVar;
		public bool disablePlayerDuringCutscenes;

		public override void InstallBindings()
		{
			Container.Install<DialogueSceneCoreInstaller>();
			
			Container.BindInterfacesAndSelfTo<CutsceneRunner>().FromSubContainerResolve().ByMethod(InstallCutsceneRunner).AsSingle();
			Container.Bind<CutsceneStateVarTracking>().AsSingle().WithArguments(runningCutsceneVar).NonLazy();
			if (disablePlayerDuringCutscenes)
				Container.BindInterfacesAndSelfTo<DisablePlayerControlsDuringCutscenes>().AsSingle().NonLazy();
		}

		protected virtual void InstallCutsceneRunner(DiContainer subContainer)
		{
			subContainer.BindInterfacesAndSelfTo<CutsceneRunner>().AsSingle();
			subContainer.Bind<DialogueRunner>().FromComponentInNewPrefab(runnerPrefab)
				.UnderTransformGroup("Dialogue Runners").AsSingle();
			subContainer.Bind<IDialogueBox>()
				.FromResolveGetter<DialogueRunner>(r => r.GetComponentInChildren<IDialogueBox>());
			subContainer.BindInterfacesAndSelfTo<DialogueBoxCommandsRunner>().AsSingle().NonLazy();
		}
	}
}
