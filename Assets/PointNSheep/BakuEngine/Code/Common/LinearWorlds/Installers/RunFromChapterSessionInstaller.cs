using PointNSheep.BakuEngine.Debugging;
using PointNSheep.BakuEngine.GameStructure.Chapters;
using PointNSheep.BakuEngine.GameStructure.Data;
using PointNSheep.BakuEngine.GameStructure.GameSessions.InstallMarkers;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.LinearWorlds
{
	//Session Context
	[CreateAssetMenu(menuName = "BakuEngine/Prototyping/Run from Chapter Session Installer")]
	public class RunFromChapterSessionInstaller : ScriptableObjectInstaller
	{
		public ChapterAssetBase backupChapter;
		public override void InstallBindings()
		{
			Debug.Log($"Running {nameof(RunFromChapterSessionInstaller)}");
			Container.Bind<RunFromRoomState>().AsSingle();
			if (!Container.HasBinding<RanFromChapterMarker>())
			{
				PnSDebugging.Log($"No {nameof(RanFromChapterMarker)} found. Skipping {nameof(RunFromChapterSessionInstaller)}", category: "BOOT",
					color: ColorUtils.PastelBlue);
				return;
			}


			var roomInfo = RunFromRoomInfo.DataInstance;
			PnSDebugging.Assert(roomInfo != null, $"No {nameof(RunFromRoomInfo)} found. Skipping {nameof(RunFromChapterSessionInstaller)}");
			
			// PnSDebugging.Log($"Running {nameof(RunFromChapterSessionInstaller)}, roomInfo == null? {roomInfo == null}");
			if (roomInfo != null)
			{
				Container.Bind<IChapterDefinition>()
					.FromInstance(roomInfo.asset.ChapterDefinition);
				Container.Bind<IChapterDefinition>()
					.WithId(RunFromIds.ActiveChapter)
					.FromInstance(roomInfo.asset.ChapterDefinition);

				var room = roomInfo.FindRoom();
				Debug.Assert(room != null);
				Container.Bind<IRoomDefinition>()
					.WithId(RunFromIds.CurrentRoom)
					.FromInstance(room);
				
				PnSDebugging.Log($"Bound to room {room.RoomId}");
			}
			else
			{
				Container.Bind<IChapterDefinition>()
					.FromInstance(backupChapter.ChapterDefinition);
				
				Container.Bind<IChapterDefinition>()
					.WithId(RunFromIds.ActiveChapter)
					.FromInstance(backupChapter.ChapterDefinition);
				
				Container.Bind<IRoomDefinition>()
					.WithId(RunFromIds.CurrentRoom)
					.FromInstance(backupChapter.ChapterDefinition.StartingRoom);
				PnSDebugging.Log($"Bound to backup chapter starting room {backupChapter.ChapterDefinition.StartingRoom.RoomId}");
			}
		}
	}
}