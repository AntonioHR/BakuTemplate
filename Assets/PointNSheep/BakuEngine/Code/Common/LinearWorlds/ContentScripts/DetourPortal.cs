using System;
using System.Linq;
using PointNSheep.BakuEngine.GameStructure.Data;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using Zenject;

namespace PointNSheep.BakuEngine.LinearWorlds
{
	public class DetourPortal : BakuTriggerBase
	{
		public enum Mode
		{
			StartDetour,
			ExitDetour,
			CompleteDetour
		}

		public Mode mode;
		[ShowIf(nameof(mode), value:Mode.StartDetour)]
		[Dropdown(nameof(_GetRoomNames))]
		public string target;
		private RunFromRoomInfo _roomInfo;
		[Inject]
		private IRoomTransitions _room;

		protected override void OnTriggered()
		{
			switch (mode)
			{
				case Mode.StartDetour:
					_room.TryEnterDetour(this, new RoomId() { key = target});
					break;
				case Mode.ExitDetour:
					_room.TryCancelDetour();
					break;
				case Mode.CompleteDetour:
					_room.OnCompleteTrigger();
					break;
				default:
					throw new ArgumentOutOfRangeException();
			}
		}
		
		#region Editor Functionality

		private string[] _GetRoomNames()
		{
			if (_roomInfo == null) return Array.Empty<string>();

			return _roomInfo.Chapter.ChapterDefinition.DetourRooms.Select(r=>r.RoomId.key).ToArray();
		}
		private void OnValidate()
		{
			if(_roomInfo == null)
				_roomInfo = FindAnyObjectByType<RunFromRoomInfo>();
		}
		#endregion
	}
}