using PointNSheep.BakuEngine.Core.Preferences;
using UnityEngine.UI;
using Zenject;

namespace PointNSheep.BakuEngine.Rumble
{
	public class RumblePreferencesUIElement : PreferenceUIElement<RumblePreferencesModule, RumblePreferences>
	{
		[Inject]
		private RumbleService _rumbleService;
		public Toggle rumbleEnabledToggle;

		protected override void OnStart()
		{
			rumbleEnabledToggle.SetIsOnWithoutNotify(Value.rumbleEnabled);
			rumbleEnabledToggle.onValueChanged.AddListener(OnRumbleEnabledChanged);
		}

		private void OnRumbleEnabledChanged(bool value)
		{
			Value.rumbleEnabled = value;
			OnAnyChange();
		}
	}
}