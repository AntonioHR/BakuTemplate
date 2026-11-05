using PointNSheep.BakuEngine.Core;
using PointNSheep.BakuEngine.GameStructure.GameSessions.Data;
using PointNSheep.BakuEngine.SceneLoading;
using UnityEngine;

namespace PointNSheep.BakuEngine.GameStructure.CoreScenes
{
	[ProjectService]
	public class CoreScenesService : BakuService<CoreScenesConfigs>
	{
		private readonly ISceneLoader _sceneLoader;
		
		public CoreScenesService(CoreScenesConfigs configs, ISceneLoader sceneLoader) : base(configs)
		{
			_sceneLoader = sceneLoader;
		}

		public async Awaitable LoadMainMenu()
		{
			await _sceneLoader.LoadMainScene(Configs.mainMenuScene.Path);
		}
		
		public async Awaitable LoadSessionRoot()
		{
			await _sceneLoader.LoadMainScene(Configs.sessionRootScene.Path);
		}
		
		public async Awaitable LoadSessionContext()
		{
			await _sceneLoader.LoadExtraScene(Configs.sessionContextScene.Path);
		}
		public async Awaitable UnloadSessionContext()
		{
			await _sceneLoader.UnloadExtraScene(Configs.sessionContextScene.Path);
		}
	}
}