using PointNSheep.BakuEngine.FloatingMessage;
using UnityEngine;

namespace PointNSheep.BakuEngine.LinearWorlds
{
	public class BasicTrialRoomPresenter
	{
		private readonly FloatingMessageManager _messageManager;

		public BasicTrialRoomPresenter(FloatingMessageManager messageManager)
		{
			_messageManager = messageManager;
		}

		public async Awaitable PresentRoomCancel()
		{
			_messageManager.SpawnGlobalMessage("Room Canceled!");
			await Awaitable.WaitForSecondsAsync(3);
		}

		public async Awaitable PresentRoomComplete()
		{
			_messageManager.SpawnGlobalMessage("Room Complete!");
			await Awaitable.WaitForSecondsAsync(3);
		}

		public async Awaitable PresentRoomFailed()
		{
			_messageManager.SpawnGlobalMessage("Failed!");
			await Awaitable.WaitForSecondsAsync(1);
		}

		public async Awaitable PresentRoomStart()
		{
			_messageManager.SpawnGlobalMessage("Start!");
			await Awaitable.WaitForSecondsAsync(1);
		}
	}
}