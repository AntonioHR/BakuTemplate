using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.Core.Preferences
{
	public abstract class PreferenceUIElement<TModule, TData> : PreferenceUIElement<TModule>
		where TModule : PreferencesModule<TData>
	{
		protected TData Value => Module.value;
	}
	public abstract class PreferenceUIElement<T> : MonoBehaviour where T : PreferencesModule
	{
		[Inject] private PreferencesService _preferencesService;
		
		protected T Module;

		private void Start()
		{
			Module = _preferencesService.GetModule<T>();
			OnStart();
		}

		protected virtual void OnStart()
		{
		}

		public void OnAnyChange()
		{
			Module.OnUpdated();
		}
	}
}