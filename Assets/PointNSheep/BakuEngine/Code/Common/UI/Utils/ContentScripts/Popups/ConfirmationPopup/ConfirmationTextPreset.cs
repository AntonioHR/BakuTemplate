using System;

namespace PointNSheep.BakuEngine.UI
{
	[Serializable]
	public class ConfirmationTextPreset
	{
		public string title;
		public string content;
		public string ok;
		public string cancel;

		public ConfirmationTextPreset()
		{
                
		}
		public ConfirmationTextPreset(string title, string content = null, string ok = null, string cancel = null)
		{
			this.title = title;
			this.content = content;
			this.ok = ok;
			this.cancel = cancel;
		}

	}
}