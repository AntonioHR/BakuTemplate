using System;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.ComponentToggles
{
	public static class GateExtensions
	{
		public static void Bind(this IGate gate, GameObject gameObject, bool triggerNow = false)
		{
			gate.AddBinding(gameObject.SetActive);
			if (triggerNow)
			{
				gameObject.SetActive(gate.IsGateOpen);
			}
		}
		public static void RemoveBinding(this IGate gate, GameObject gameObject)
		{
			gate.RemoveBinding(gameObject.SetActive);
		}
		
		public static void Bind(this IGate gate, Behaviour behaviour, bool triggerNow = false)
		{
			gate.AddBinding(behaviour.SetEnabled);
			if (triggerNow)
			{
				behaviour.SetEnabled(gate.IsGateOpen);
			}
		}
		public static void RemoveBinding(this IGate gate, Behaviour behaviour)
		{
			gate.RemoveBinding(behaviour.SetEnabled);
		}


		private static void SetEnabled(this Behaviour behaviour, bool enabled)
		{
			behaviour.enabled = enabled;
		}
		
		public static void Bind(this IGate gate, Action<bool> behaviour, bool triggerNow = false)
		{
			gate.AddBinding(behaviour);
			if (triggerNow)
			{
				behaviour(gate.IsGateOpen);
			}
		}
		
		public static async Awaitable AwaitAndDispose(this GateHandle handle, float time)
		{
			await Awaitable.WaitForSecondsAsync(time);
			
			handle.Dispose();
		}
	}
}