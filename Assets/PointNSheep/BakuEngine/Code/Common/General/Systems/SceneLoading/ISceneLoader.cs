using System;
using System.Threading.Tasks;
using UnityEngine;

namespace PointNSheep.BakuEngine.SceneLoading
{
	public interface ISceneLoader
	{
		public event Action MainSceneChanging;
		public event Action MainSceneChanged;
		
		Awaitable LoadMainScene(string targetScene);
		Awaitable UnloadCurrentMainScene();
		
		Awaitable LoadExtraScene(string targetScene);
		Awaitable UnloadExtraScene(string targetScene);
	}
}