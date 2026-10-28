using System;
using UnityEngine.Localization;

namespace PointNSheep.BakuEngine.UI
{
	[Serializable]
	public class LocalizedConfirmationTextPreset
	{
		public LocalizedString title;
		public LocalizedString content;
		public LocalizedString ok;
		public LocalizedString cancel;
		
		public ConfirmationTextPreset ToConfirmationTextPreset()
		{
			return new ConfirmationTextPreset(
				title.GetLocalizedString(),
				content?.GetLocalizedString(),
				ok?.GetLocalizedString(),
				cancel?.GetLocalizedString()
			);
		}

	}
}