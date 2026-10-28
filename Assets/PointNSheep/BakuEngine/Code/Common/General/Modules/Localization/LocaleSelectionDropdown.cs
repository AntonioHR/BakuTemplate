using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.Core.Preferences;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UI;
using Zenject;

namespace PointNSheep.BakuEngine.Localization
{
	public class LocaleSelectionDropdown : PreferenceUIElement<LocalizationPreferencesModule, LocalizationPreferences>
	{
		[Inject]
		private LocalizationService _service;
		public TMP_Dropdown dropdown;
		private List<Locale> _locales;

		protected override void OnStart()
		{
			_locales = _service.AllLocales.ToList();
			dropdown.ClearOptions();

			string FormatLocaleName(Locale l)
			{
				var name = l.LocaleName;
				int codePos = name.LastIndexOf('(');
				return codePos >= 0 ? name.Substring(0, codePos - 1) : name;
			}

			dropdown.AddOptions(_locales.Select(FormatLocaleName).ToList());
			dropdown.onValueChanged.AddListener(OnLanguageChanged);
			var curIndex = _locales.IndexOf(_service.GetLocaleByCode(Value.activeLocale));
			dropdown.SetValueWithoutNotify(curIndex);
		}

		private void OnLanguageChanged(int index)
		{
			Value.activeLocale = _locales[index].Identifier.Code;
			OnAnyChange();
		}
	}
}