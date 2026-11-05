using System;
using System.Collections.Generic;
using PointNSheep.BakuEngine.Core;
using PointNSheep.BakuEngine.Core.Persistence.Data.SaveSlots;
using PointNSheep.BakuEngine.Debugging;
using PointNSheep.BakuEngine.GameStructure.Chapters;
using PointNSheep.BakuEngine.GameStructure.CoreScenes;
using PointNSheep.BakuEngine.GameStructure.GameSessions.Data;
using PointNSheep.BakuEngine.SceneLoading;
using TriInspector;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.GameStructure.GameSessions.Installers
{
	[CreateAssetMenu(menuName = "BakuEngine/Prototyping/Run from Session Project Installer")]
	public class RunFromSessionProjectScriptableObjectInstaller : ScriptableObjectInstaller
	{

		public CoreScenesConfigs coreScenesConfigs;
		public MockSessionParams sessionParams;
		public override void InstallBindings()
		{
			if (SceneUtils.IsSceneActive(coreScenesConfigs.mainMenuScene.Path) || SceneUtils.IsSceneActive(coreScenesConfigs.bootScene.Path))
				return;
			
			PnSDebugging.Log($"Booting from a scene where Session should already be started, setting up the Run from Session Installer", category:"BOOT");

			var sessionStartParams = new GameSessionParameters(sessionParams.SaveInfo, sessionParams.ModuleSaveDataList,
				sessionParams.IsNewGame);
			Container.BindInterfacesAndSelfTo<GameSessionParameters>().FromInstance(
				sessionStartParams);
			Container.Bind<GameSessionParameters>().WithId(RunFromIds.SessionStartParams).FromInstance(sessionStartParams);
		}
	
		[Serializable]
		public class MockSessionParams
		{
			[SerializeReference]
			[SerializeField]
			private ISaveSlotInfo saveSlotInfo;
			[SerializeField]
			[SerializeReference]
			private List<IModuleSaveData> moduleSaveData;
			[SerializeField]
			private bool isNewGame;


			public ISaveSlotInfo SaveInfo => saveSlotInfo;
			public List<IModuleSaveData> ModuleSaveDataList => moduleSaveData;
			public bool IsNewGame => isNewGame;
		}
	}
}