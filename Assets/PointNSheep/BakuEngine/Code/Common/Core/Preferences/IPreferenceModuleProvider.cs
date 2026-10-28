using System;

namespace PointNSheep.BakuEngine.Core.Preferences
{
	public interface IPreferenceModuleProvider
	{
		T GetModule<T>(Func<T> newModuleBuilder) where T : PreferencesModule;
	}
}