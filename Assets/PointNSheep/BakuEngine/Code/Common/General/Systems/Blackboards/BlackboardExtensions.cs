using System;
using PointNSheep.BakuEngine.Debugging;

namespace PointNSheep.BakuEngine.Blackboards
{
	public static class BlackboardExtensions
	{
		public static void MergeInto(this Blackboard bb, Blackboard other)
		{
			foreach (var kvp in bb)
			{
				other[kvp.Key] = kvp.Value;
			}
		}
		public static T GetValue<T>(this Blackboard bb, string key)
		{
			var value = bb[key];
			return VerifyAndCast<T>(value, key);
		}
		public static T GetValueOrCreateDefault<T>(this Blackboard bb, string key, T defaultValue)
		{
			if (bb.TryGetValue(key, out var value))
			{
				return VerifyAndCast<T>(value, key);
			}

			bb[key] = defaultValue;
			return defaultValue;
		}
		public static T GetValueOrCreateDefault<T>(this Blackboard bb, string key, Func<T> defaultValueAction)
		{
			if (bb.TryGetValue(key, out var value))
			{
				return VerifyAndCast<T>(value, key);
			}

			var defaultValue = defaultValueAction.Invoke();
			bb[key] = defaultValue;
			return defaultValue;
		}
		public static void SetValue<T>(this Blackboard bb, string key, T value)
		{
			bb[key] = value;
		}
		private static T VerifyAndCast<T>(object value, string key)
		{
			if (value is T result)
			{
				return result;
			}
			else
			{
				PnSDebugging
					.LogError($"Value for key {key} is not of type {typeof(T).Name}, it is {value?.GetType()} instead");
				throw new System.InvalidCastException();
			}
		}
        
	}
}