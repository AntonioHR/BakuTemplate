using System;
using UnityEngine.Localization;
using UnityEngine.Serialization;

namespace PointNSheep.BakuEngine.UI
{
	[Serializable]
	public class LocalizedMessage
	{
		public LocalizedString title;
		public LocalizedString content;
	}
}