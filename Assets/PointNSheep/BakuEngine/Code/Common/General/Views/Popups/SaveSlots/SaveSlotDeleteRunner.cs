using System;
using PointNSheep.BakuEngine.Core.Persistence;
using PointNSheep.BakuEngine.Core.Persistence.Data.SaveSlots;

namespace PointNSheep.BakuEngine.Views
{
	public class SaveSlotDeleteRunner : IDisposable
	{
		private readonly SaveSlotPopupViewController _controller;
		private readonly ISaveSlotDeleter _deleter;

		public SaveSlotDeleteRunner(SaveSlotPopupViewController controller, ISaveSlotDeleter deleter)
		{
			_controller = controller;
			_deleter = deleter;
			_controller.SaveSlotDeleteRequested += OnRequest;
		}

		private void OnRequest(ISaveSlotInfo saveSlot)
		{
			_deleter.Delete(saveSlot);
		}

		public void Dispose()
		{
			_controller.SaveSlotDeleteRequested -= OnRequest;
		}
	}
}