using System;
using UnityEngine;

public static class AwaitableExtensions 
{
	public static async void FireAndForget(this Awaitable awaitable, string context = null)
	{
		try 
		{
			Debug.Log($"Awaiting {context ?? "operation"}...");
			await awaitable;
		}
		catch (Exception ex)
		{
			Debug.LogError($"Async operation failed{(context != null ? $" in {context}" : "")}: {ex}");
		}
	}
	
	public static async void FireAndForget(this Func<Awaitable> awaitable, string context = null)
	{
		try 
		{
			Debug.Log($"Awaiting {context ?? awaitable.Method.Name}...");
			await awaitable.Invoke();
		}
		catch (Exception ex)
		{
			Debug.LogError($"Async operation failed{(context != null ? $" in {context}" : "")}: {ex}");
		}
	}
}