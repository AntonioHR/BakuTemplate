using PointNSheep.BakuEngine.Core.Initialization;
using PointNSheep.BakuEngine.Debugging;
using UnityEditor;
using UnityEngine;

namespace PointNSheep.BakuEngine.Editor.Editor.Core
{
	[InitializeOnLoad]
	public class BakuEngineRunFromSceneRegistrator
	{
		static BakuEngineRunFromSceneRegistrator()
		{
			if (EditorApplication.isPlayingOrWillChangePlaymode)
			{
				var gameInfoRef = BakuEngineEditorUtils.FindObjectInAllScenes<RunFromSceneInfo>();
				PnSDebugging.Log($"Run Info reference: {gameInfoRef}", category:"Initialization");
				if(gameInfoRef != null)
					gameInfoRef.Register();
			}
		}
		
	}
}