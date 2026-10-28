using System;
using PointNSheep.BakuEngine.Core.Preferences;
using UnityEngine.Localization.Settings;
using Zenject;

namespace PointNSheep.BakuEngine.Localization
{
	public class LocalizationPreferencesRunner : PreferencesRunner<LocalizationPreferencesModule, LocalizationPreferences>
	{
		private readonly LocalizationService _localizationService;

		public LocalizationPreferencesRunner(LocalizationService localizationService)
		{
			_localizationService = localizationService;
		}

		protected override void Refresh(LocalizationPreferences value)
		{
			_localizationService.SetLocaleByCode(value.activeLocale);
		}

		protected override LocalizationPreferences BuildNewData()
		{
			
			var locale = LocalizationSettings.SelectedLocale.Identifier.Code;
			return new LocalizationPreferences()
			{
				activeLocale = locale
			};
		}
	}
}