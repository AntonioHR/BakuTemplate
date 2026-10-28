using System;

namespace PointNSheep.BakuEngine.BakuVars
{
	public interface IBakuVarsStorage
	{
		object GetValueOrCreateDefault(BakuVar var);
		void SetValue(BakuVar var, object value);
		void AddListener(BakuVar variable, Action<object> onVarChange);
		void RemoveListener(BakuVar variable, Action<object> onVarChange);
	}
}