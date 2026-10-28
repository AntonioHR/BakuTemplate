using UnityEngine.SceneManagement;

namespace PointNSheep.BakuEngine.SceneLoading
{
	public static class SceneUtils
	{
		public static Scene? FindActiveScene(string scene)
		{
			for (int i = 0; i < SceneManager.sceneCount; i++)
			{
				var sceneAt = SceneManager.GetSceneAt(i);
				if (sceneAt.name == scene || sceneAt.path == scene)
				{
					return sceneAt;
				}
			}

			return null;
		}
		public static bool IsSceneActive(string scene)
		{
			for (int i = 0; i < SceneManager.sceneCount; i++)
			{
				var sceneAt = SceneManager.GetSceneAt(i);
				if (sceneAt.name == scene || sceneAt.path == scene)
				{
					return true;
				}
			}

			return false;
		}
		
		public static Scene GetBottomScene()
		{
			return SceneManager.GetSceneAt(SceneManager.sceneCount - 1);
		}
	}
}