using System;
using System.Collections;
using System.Threading;
using UnityEngine;

namespace PointNSheep.BakuEngine.Wait
{
	public static class AsyncWait
	{

		public static async Awaitable ForSecondsThenDo(float time, Action callback)
		{
			await Awaitable.WaitForSecondsAsync(time);
			FireCallback(callback);
		}

		public static async Awaitable OneFrameThenDo(Action callback)
		{
			await Awaitable.EndOfFrameAsync();
			FireCallback(callback);
		}

		public static async Awaitable UntilThenDo(Func<bool> condition, Action callback)
		{
			await WaitUntil(condition);
			FireCallback(callback);
		}

		private static async Awaitable WaitUntil(Func<bool> condition)
		{
			try
			{
				while (!condition())
				{
					await Awaitable.NextFrameAsync();
				}
			}
			catch (Exception e)
			{
				Console.WriteLine(e);
				throw;
			}
		}

		private static void FireCallback(Action callback)
		{
			try
			{
				callback();
			}
			catch (Exception e)
			{
				Console.WriteLine(e);
				throw;
			}
		}

	}
}