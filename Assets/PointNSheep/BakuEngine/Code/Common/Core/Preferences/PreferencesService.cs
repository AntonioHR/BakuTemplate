using System;
using System.Collections.Generic;
using System.Linq;
using Zenject;

namespace PointNSheep.BakuEngine.Core.Preferences
{
	[ProjectService]
	public class PreferencesService : BakuService, IPreferenceModuleProvider

	{
		private readonly PreferencesReader _reader;
		private readonly PreferencesWriter _writer;
		private Dictionary<Type, PreferencesModule> _modules;

		public PreferencesService(PreferencesReader reader, PreferencesWriter writer)
		{
			_reader = reader;
			_writer = writer;
		}

		public PreferencesSaveData Data { get; set; }

		[Inject]
		private void Init()
		{
			Data = _reader.Load();
			GenerateModulesTable();
		}

		private void GenerateModulesTable()
		{
			_modules = Data.Modules.ToDictionary(m => m.GetType());
		}


		public T GetModule<T>() where T : PreferencesModule
		{
			if (!_modules.TryGetValue(typeof(T), out var module))
			{
				throw new Exception($"Can't find module {typeof(T)}. Should this be initialized somewhere else if missing from persistence?");
			}

			return module as T;
			
		}
		public T GetModule<T>(Func<T> newModuleBuilder) where T : PreferencesModule
		{
			if (!_modules.TryGetValue(typeof(T), out var module))
			{
				module = newModuleBuilder();
				_modules[typeof(T)] = module;
				Data.Modules.Add(module);
			}

			return module as T;
		}

		public void WriteToFile()
		{
			_writer.SaveHeader(Data);
		}
	}
}