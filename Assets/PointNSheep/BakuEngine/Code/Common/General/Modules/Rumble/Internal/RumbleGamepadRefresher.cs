using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.TimeManipulation;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

namespace PointNSheep.BakuEngine.Rumble
{
	public class RumbleGamepadRefresher
	{
		private const float StopRepeatWindow = 0.5f;
		private const float StopRepeatInterval = 0.1f;
		
		private Observable<bool> _blocked = new Observable<bool>();
		public bool Blocked => _blocked.Value;

		private readonly Dictionary<Gamepad, GamepadRumbleState> _states;

		private readonly Dictionary<Gamepad, Vector2> _targetsCache;

		public RumbleGamepadRefresher()
		{
			_states = new Dictionary<Gamepad, GamepadRumbleState>();
			_targetsCache = new Dictionary<Gamepad, Vector2>();
		}
		

		public void Begin()
		{
			_targetsCache.Clear();
		}
		public void Register(Gamepad gamepad, Vector2 speeds)
		{
			_targetsCache.TryGetValue(gamepad, out var current);
			_targetsCache[gamepad] = new Vector2(Mathf.Max(current.x, speeds.x), Mathf.Max(current.y, speeds.y));
		}
		public void Complete()
		{
			foreach (var kvp in _targetsCache)
			{
				Send(kvp.Key, kvp.Value);
			}

			foreach (var kvp in _states)
			{
				if (!_targetsCache.ContainsKey(kvp.Key))
				{
					Send(kvp.Key, kvp.Value, Vector2.zero);
				}
			}
		}
		
		
		private void Send(Gamepad pad, Vector2 speeds)
		{
			if (pad == null || !pad.added)
				return;

			if (!_states.TryGetValue(pad, out var state))
			{
				state = new GamepadRumbleState();
				_states[pad] = state;
			}

			Send(pad, state, speeds);
		}
		private static void Send(Gamepad pad, GamepadRumbleState state, Vector2 speeds)
		{
			if (pad == null || !pad.added)
				return;

			bool stopping = speeds == Vector2.zero;
			bool changed = state.Speeds != speeds;

			if (changed)
			{
				if (stopping)
				{
					pad.ResetHaptics();
					state.ResendLimitTimer.StartCountdown(StopRepeatWindow);
					state.ResendTimer.ResetToDelay(StopRepeatInterval);
				}
				else
				{
					pad.SetMotorSpeeds(speeds.x, speeds.y);
				}
				state.Speeds = speeds;
			}
			else if (stopping && !state.ResendLimitTimer.CountdownOver && state.ResendTimer.Check())
			{
				pad.ResetHaptics();
			}
		}
		
		public void ResetAllGamepads()
		{
			foreach (var g in Gamepad.all)
			{
				g.ResetHaptics();
			}
			_states.Clear(); // devices are at zero now; forget what we thought we'd sent
		}
		
		// public void 

		public void Tick(IEnumerable<RumbleInstance> instance, out IEnumerable<RumbleInstance> toRemove)
		{

			toRemove = Enumerable.Empty<RumbleInstance>();

		}

		public class GamepadRumbleState
		{
			//X is Low, Y is High
			public Vector2 Speeds;
			public IntervalTimer ResendTimer = IntervalTimer.CreateAvailable(StopRepeatWindow, true);
			public Timer ResendLimitTimer = Timer.CreateStopped(Timer.TimeMode.Real);
		}
	}

	public static class RumbleExtensions
	{
		
#if UNITY_SWITCH
        private const float rumbleStrength = 0.6f;
#else
		private const float rumbleStrength = 1f;
#endif
		
		public static Vector2 Evaluate(this RumbleInstance r, float now)
		{
			var p = r.Pattern;
			// duration <= 0 would give NaN, and NaN motor speeds are undefined behaviour on HID devices
			float t = p.duration > 0f ? ((now - r.StartTime) / p.duration) % 1f : 0f;
			float e = p.curve.Evaluate(t) * rumbleStrength;
			float low = p.lowFrequency * e * p.curveLow.Evaluate(t);
			float high = p.highFrequency * e * p.curveHigh.Evaluate(t);
			return new Vector2(Quantize(low), Quantize(high));
		}

		// Motors are 8 bit on most pads. Quantizing avoids sending a new report for changes the hardware can't express.
		private static float Quantize(float v) => Mathf.Round(Mathf.Clamp01(v) * 255f) / 255f;
	}
}