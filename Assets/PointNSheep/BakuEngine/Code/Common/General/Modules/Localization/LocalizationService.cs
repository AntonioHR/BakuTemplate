using System.Collections.Generic;
using System.Linq;
using ModestTree;
using PointNSheep.BakuEngine.Audio;
using PointNSheep.BakuEngine.Core;
using PointNSheep.BakuEngine.Core.Preferences;
using PointNSheep.BakuEngine.Debugging;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using Zenject;

namespace PointNSheep.BakuEngine.Localization
{
	public class LocalizationPreferencesModule : PreferencesModule<LocalizationPreferences>
	{
		
	}

	public class LocalizationPreferences
	{
		public string activeLocale;
	}
	
	

	[ProjectService]
	public class LocalizationService : BakuService<LocalizationServiceConfigs>
	{
		private List<Locale> _locales;
		private Dictionary<string, Locale> _localesByCode;

		public LocalizationService(LocalizationServiceConfigs configs) : base(configs)
		{
		}

		public Locale CurrentLocale =>LocalizationSettings.SelectedLocale;
		public IReadOnlyList<Locale> AllLocales => _locales;

		[Inject]
		private void Init()
		{
			var disabledCodes = new HashSet<string>(Configs.disabledLocales.Select(l => l.Identifier.Code));
			_locales = LocalizationSettings.AvailableLocales
				.Locales.Where(l=> !disabledCodes.Contains(l.Identifier.Code)).ToList();
			_localesByCode = _locales.ToDictionary(l => l.Identifier.Code);
		}
		
		public void DebugCycleLocale()
		{
			var locale = LocalizationSettings.SelectedLocale;
			int index = _locales.IndexOf(locale);

			int next = (index + 1) % _locales.Count;
			SetLocale(_locales[next]);
		}
			
		public void SetLocale(Locale targetLocale)
		{
			LocalizationSettings.SelectedLocale = targetLocale;
		}

		public void SetLocaleByCode(string code)
		{
			if (!_localesByCode.TryGetValue(code, out var locale))
			{
				PnSDebugging.LogError($"No Locale found with code {code}");
				return;
			}
			
			SetLocale(locale);
		}

		public Locale GetLocaleByCode(string code)
		{
			return _localesByCode[code];
		}
	}
}