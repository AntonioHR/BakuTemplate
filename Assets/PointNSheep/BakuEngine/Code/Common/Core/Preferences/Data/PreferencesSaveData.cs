using System;
using System.Collections.Generic;

namespace PointNSheep.BakuEngine.Core.Preferences
{
	[Serializable]
	public class PreferencesSaveData
	{
		public List<PreferencesModule> Modules = new List<PreferencesModule>();
	}
}