using System;
using System.Collections.Generic;
using PointNSheep.BakuEngine.Core;

namespace PointNSheep.Common.Dialogue
{
	[Serializable]
	public class YarnDialogueSaveData : IModuleSaveData
	{
		public Dictionary<string, float> Floats = new Dictionary<string, float>();
		public Dictionary<string, string> Strings = new Dictionary<string, string>();
		public Dictionary<string, bool> Bools = new Dictionary<string, bool>();
	}
}