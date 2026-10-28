using System.Collections.Generic;
using PointNSheep.BakuEngine.Common.Core;
using UnityEngine;
using UnityEngine.Localization;

namespace PointNSheep.BakuEngine.Localization
{
	[CreateAssetMenu(menuName = "BakuEngine/Localization/Service Configs")]
	public class LocalizationServiceConfigs : BakuConfigs
	{
		public List<Locale> disabledLocales;
	}
}