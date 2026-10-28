using PointNSheep.BakuEngine.Debugging;
using PointNSheep.BakuEngine.GameStructure.Data;
using TriInspector;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.LinearWorlds
{
	public class BasicRoomDebugFlowButtons : MonoBehaviour
	{
		[Inject]
		private IRoomTransitions _room;
		[Inject]
		private LinearWorldChapterFlow _chapterFlow;

		[Inject]
		private DebugService _debugService;

		[Button]
		public void RoomFail()
		{
			_room.OnFailTrigger();
		}
		[Button]
		public void RoomComplete()
		{
			_room.OnCompleteTrigger();
		}

		[Button]
		private void ChapterComplete()
		{
			_room.ForceChapterComplete();
		}

		private void OnGUI()
		{
			if(!_debugService.ShowDebugControls)
				return;
			
			GUILayout.Label($"Current Room: {_chapterFlow.CurrentRoomDefinition.RoomId}");
			GUILayout.Label("Debug Buttons");
			if (GUILayout.Button("Fail Room"))
			{
				RoomFail();
			}

			if (GUILayout.Button("Complete Room"))
			{
				
				RoomComplete();
			}
			if (GUILayout.Button("Complete Chapter"))
			{
				
				ChapterComplete();
			}
		}
	}
}