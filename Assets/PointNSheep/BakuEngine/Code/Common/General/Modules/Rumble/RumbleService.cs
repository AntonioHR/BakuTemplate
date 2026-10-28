using System;
using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.ComponentToggles;
using PointNSheep.BakuEngine.Core;
using PointNSheep.BakuEngine.Debugging;
using PointNSheep.BakuEngine.TimeManipulation;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

namespace PointNSheep.BakuEngine.Rumble
{
    [ProjectService]
    public class RumbleService : BakuService<RumbleConfigs>, ILateTickable, IDisposable
    {
        public readonly BlockGate RumbleBlockGate = new BlockGate();

        private readonly PauseService _pauseService;
        private readonly RumbleGamepadRefresher _gamepadRefresher;
        private List<RumbleInstance> _activeRumbles;
        
#if UNITY_SWITCH
        private const float rumbleStrength = 0.6f;
#else
        private const float rumbleStrength = 1f;
#endif

        public RumbleService(RumbleConfigs configs, PauseService pauseService) : base(configs)
        {
            _pauseService = pauseService;
            _gamepadRefresher = new RumbleGamepadRefresher();
        }

        public bool BeginRumble(out RequestHandle handle) => BeginRumble(Configs.defaultRumblePattern, out handle);
        public bool BeginRumble(float duration, out RequestHandle handle) => BeginRumble(Configs.defaultRumblePattern, out handle, duration);
        public bool BeginRumbleLooped(out RequestHandle handle) => BeginRumble(Configs.defaultRumblePattern, out handle, loop: true);

        #region Lifecycle
        [Inject]
        private void Init()
        {
            _activeRumbles = new List<RumbleInstance>();
            _pauseService.PauseStateChanged += OnPauseStateChanged;
            RumbleBlockGate.AddBinding(RumbleBlockedChanged);
        }

        public void LateTick()
        {
            RefreshRumbles();
        }

        public void Dispose()
        {
            if (_pauseService != null)
                _pauseService.PauseStateChanged -= OnPauseStateChanged;
            ResetAllGamepads();
        }
        #endregion

        #region EventListeners
        private void RumbleBlockedChanged(bool blocked)
        {
            if (blocked)
            {
                ResetAllGamepads();
                _activeRumbles.Clear();
            }
        }
        private void OnPauseStateChanged(bool isPaused)
        {
            if (isPaused)
            {
                ResetAllGamepads();
            }
            else if(RumbleBlockGate.IsFree)
            {
                RefreshRumbles();
            }
        }
        #endregion



        public bool BeginRumble(RumblePattern pattern, out RequestHandle handle, float? durationOverride = null, bool loop = false)
        {
            handle = null;
            if(!RumbleBlockGate.IsFree)
                return false;
            
            if (pattern == null)
                pattern = Configs.defaultRumblePattern;
            
            var gamepad = Gamepad.current;

            if (gamepad != null)
            {
                handle = AddNewRumble(pattern, gamepad, durationOverride, loop);
                return true;
            }
            else
            {
                Debug.LogWarning("Rumble was not activated because no gamepad was found");
                return false;
            }
        }
        private RequestHandle AddNewRumble(RumblePattern pattern, Gamepad gamepad, float? durationOverride, bool loop = false)
        {
            var instance = new RumbleInstance()
            {
                StartTime = Time.unscaledTime,
                Loop =  loop,
                EndTime = loop? float.PositiveInfinity: (Time.unscaledTime + (durationOverride ?? pattern.duration)),
                Gamepad = gamepad,
                Pattern = pattern
            };
            _activeRumbles.Add(instance);
            _activeRumbles = _activeRumbles.OrderBy(r => r.EndTime).ToList();
            var handle = new RequestHandle(()=>RemoveRumble(instance));
            instance.Handle = handle;
            return handle;
        }
        private void RemoveRumble(RumbleInstance rumble)
        {
            _activeRumbles.Remove(rumble);
            _activeRumbles = _activeRumbles.OrderBy(r => r.EndTime).ToList();
            rumble.Gamepad.ResetHaptics();
        }

        
        private void RefreshRumbles()
        {
            if(_pauseService.IsPaused)
                return;
            
            _gamepadRefresher.Begin();
            
            if (_activeRumbles.Count == 0)
            {
                ResetAllGamepads();
            }
            
            for (int i = 0; i < _activeRumbles.Count; i++)
            {
                var r = _activeRumbles[i];
                if (Time.unscaledTime > r.EndTime)
                {
                    PnSDebugging.Log($"Removed Rumble with pattern{r.Pattern.name}", category: "Rumble",
                        color: Color.orangeRed);
                    _activeRumbles.RemoveAt(i);
                    r.Dispose();
                    i--;
                }
                else
                {
                    var value = r.Evaluate(Time.unscaledTime);
                    _gamepadRefresher.Register(r.Gamepad, value);
                }
                _gamepadRefresher.Complete();
            }
        }
        private void ResetAllGamepads()
        {
            _gamepadRefresher.ResetAllGamepads();
        }
    }
}