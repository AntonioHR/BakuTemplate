using System;
using JetBrains.Annotations;
using PointNSheep.BakuEngine.BakuVars;
using PointNSheep.BakuEngine.Blackboards;
using PointNSheep.BakuEngine.Core;
using Zenject;

namespace PointNSheep.BakuEngine.BakuVars
{
	[ProjectService]
	[UsedImplicitly]
	public class BakuVarsStorageService : BakuService, IDisposable, IBakuVarsStorage
	{
		private readonly ScopedBlackboard _blackboard = new();

		public void Dispose()
		{
			_blackboard?.Dispose();
		}

		public object GetValueOrCreateDefault(BakuVar var)
		{
			return _blackboard.GetValueOrCreateDefault(var.Id, var.scope, var.DefaultValue);
		}

		public void SetValue(BakuVar var, object value)
		{
			_blackboard.SetValue(var.Id, value, var.scope);
		}

		public void AddListener(BakuVar variable, Action<object> onVarChange)
		{
			_blackboard.AddListener(variable.Id, onVarChange);
		}
		public void RemoveListener(BakuVar variable, Action<object> onVarChange)
		{
			_blackboard.RemoveListener(variable.Id, onVarChange);
		}
	}

	public static class BakuVarsUtils
	{
		private static BakuVarsStorageService _serviceInstance;

		private static BakuVarsStorageService Service
		{
			get
			{
				_serviceInstance ??= ProjectContext.Instance.Container.Resolve<BakuVarsStorageService>();
				return _serviceInstance;
			}
		}
		
		
		public static object GetRawValue(this BakuVar var)
		{
			return Service.GetValueOrCreateDefault(var);
		}

		public static void SetRawValue(this BakuVar var, object value)
		{
			Service.SetValue(var, value);
		}
	}
}