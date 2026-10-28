using System;
using System.Threading.Tasks;
using UnityEngine;

public static class TaskExtensions 
{
	public static async void FireAndForget(this Task task, string context = null)
	{
		try 
		{
			await task;
		}
		catch (Exception ex)
		{
			Debug.LogError($"Async operation failed{(context != null ? $" in {context}" : "")}: {ex}");
		}
	}
	
	
	public static async void FireAndForget(this Func<Task> task, string context = null)
	{
		try 
		{
			Debug.Log($"Awaiting {context ?? "operation"}...");
			await task.Invoke();
		}
		catch (Exception ex)
		{
			Debug.LogError($"Async operation failed{(context != null ? $" in {context}" : "")}: {ex}");
		}
	}
}