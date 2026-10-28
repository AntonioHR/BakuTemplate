using PointNSheep.BakuEngine.Core.Persistence.Internal;
using TriInspector;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.Core.Persistence.Prototyping
{
	public class GameSaverDebugControls : MonoBehaviour
	{
		[Inject]
		private GameSaver _saver;

		[Button]
		public void Save()
		{
			_saver.SaveGame();
		}

		private void OnGUI()
		{
			GUILayout.Label("Save Debug");
			if (GUILayout.Button("Save"))
			{
				Save();
			}
		}
	}
}