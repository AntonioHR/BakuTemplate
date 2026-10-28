using System;
using System.Collections.Generic;
using PointNSheep.BakuEngine.Core.Persistence.Data.SaveSlots;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.Core.Persistence.Prototyping
{
	public class MockSaveSlotContentLoaderService : ISaveSlotContentLoader
	{
		private readonly SaveSlotContent _parameters;

		public MockSaveSlotContentLoaderService(SaveSlotContent parameters)
		{
			_parameters = parameters;
		}

		public SaveSlotContent LoadSlotContent(int index)
		{
			return _parameters;
		}
	}
}