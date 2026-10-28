using System;
using System.Collections.Generic;
using PointNSheep.BakuEngine.Core.Persistence.Data.SaveSlots;
using UnityEngine;

namespace PointNSheep.BakuEngine.Core.Persistence.Prototyping
{
	public class MockSaveAccountHeaderService : ISaveAccountHeaderProvider
	{

		private readonly SaveAccountHeader _parameters;

		public MockSaveAccountHeaderService(SaveAccountHeader parameters)
		{
			this._parameters = parameters;
		}

		public SaveAccountHeader GetSaveHeader(bool forceReload)
		{
			return _parameters;
		}
	}
}