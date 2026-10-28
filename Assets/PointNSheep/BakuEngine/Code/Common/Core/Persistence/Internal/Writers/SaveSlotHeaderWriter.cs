using System.Linq;
using PointNSheep.BakuEngine.Core.Persistence.Data.SaveSlots;
using UnityEngine;

namespace PointNSheep.BakuEngine.Core.Persistence.Internal
{
	public class SaveSlotHeaderWriter
	{
		private readonly ISaveAccountHeaderProvider _headerProvider;
		private readonly SaveAccountHeaderWriter _headerWriter;

		public SaveSlotHeaderWriter(ISaveAccountHeaderProvider headerProvider, SaveAccountHeaderWriter headerWriter)
		{
			_headerProvider = headerProvider;
			_headerWriter = headerWriter;
		}

		public void Write(int slotIndex, ISaveSlotInfo info)
		{
			var header = _headerProvider.GetSaveHeader();
			Debug.Assert(header.saveSlots.Count > slotIndex, $"Save Slot Index {slotIndex} is out of range.");
			Debug.Assert(header.saveSlots[slotIndex].Index == slotIndex, $"Save Slot at index {slotIndex} is incorrect. Expected: {slotIndex}, Actual: {header.saveSlots[slotIndex].Index}");
			header.saveSlots.RemoveAt(slotIndex);
			header.saveSlots.Insert(slotIndex, info);
			_headerWriter.SaveHeader(header);
		}
	}
}