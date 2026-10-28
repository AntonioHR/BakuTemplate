using System;
using Zenject;

namespace PointNSheep.BakuEngine.Core.Preferences
{
	public abstract class PreferencesRunner<TModule, TData> : IDisposable where TModule : PreferencesModule<TData>, new()
	{
		private TModule _module;
		

		protected virtual void Init() { }
		protected abstract void Refresh(TData value);
		protected abstract TData BuildNewData();
		protected virtual void OnDispose() { }

		[Inject]
		private void Init(PreferencesService preferencesService)
		{
			Init();
			_module = preferencesService.GetModule(CreateNewModule);
			_module.Updated += OnPreferencesUpdated;
			OnPreferencesUpdated();
		}


		private TModule CreateNewModule()
		{
			return new TModule()
			{
				value = BuildNewData()
			};
		}

		public void Dispose()
		{
			_module.Updated -= OnPreferencesUpdated;
			OnDispose();
		}

		private void OnPreferencesUpdated()
		{
			Refresh(_module.value);
		}
	}
}