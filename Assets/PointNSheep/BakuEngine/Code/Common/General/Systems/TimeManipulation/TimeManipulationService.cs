using System;
using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.Core;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using Zenject;
using Debug = UnityEngine.Debug;
using Timer = PointNSheep.BakuEngine.Utils.Timer;

namespace PointNSheep.BakuEngine.TimeManipulation
{
    [ProjectService]
    public class TimeManipulationService : BakuService<TimeManipulationConfigs>, ITickable, IDisposable
    {
        private const float BaseTimeScale = 1.0f;
        public event Action<bool> FreezeStateChanged;
        //Public Properties
        public bool IsFrozen =>_freezeRequest.HasAny;
        //Private Variables
        private readonly List<Modifier> _modifiers = new  List<Modifier>();
        private Count _freezeRequest;
        private float _timeScale  = 1;
        public TimeManipulationService(TimeManipulationConfigs configs) : base(configs)
        {
        }

        //Public Functions
        public void AddModifierByPreset(string id, Action callback) => AddModifier(Configs.presets[id], callback);
        public void AddModifier(ModifierPreset preset, Action callback) => AddModifier(preset.scale, preset.duration, preset.falloffStart, callback);
        public void AddModifier(float scale, float duration, float falloffStart, Action callback)
        {
            //UnityEngine.Debug.Break();
            var modifier = new Modifier()
            {
                scale = scale,
                timer = Timer.CreateWithCountdown(duration, timeMode:Timer.TimeMode.Real),
                falloffTime = duration *(1 - falloffStart),
                callback = callback
            };
            _modifiers.Add(modifier);
            
            if(_freezeRequest.HasAny)
                modifier.timer.Pause();
            
            RefreshScale();
            Debug.Log($"Added Modifier {scale}, time scale now {this._timeScale}");
        }
        public void AddFreeze()
        {
            if(_freezeRequest.CountUp())
            {
                Freeze();
            }
        }

        public void RemoveFreeze()
        {
            if(_freezeRequest.CountDown())
            {
                Unfreeze();
            }
        }

        private void RefreshScale()
        {
            _timeScale = IsFrozen? 0 : _modifiers.Aggregate(BaseTimeScale, (val, mod) => val * Mathf.Lerp(mod.scale, 1, mod.currentFalloff));
            UnityEngine.Time.timeScale = _timeScale;
        }

        #region Interface Implementations
        void ITickable.Tick()
        {
            var over = _modifiers.Where(m=>m.timer.CountdownOver).ToArray();
            _modifiers.RemoveAll(m=>over.Contains(m));
            foreach (var mod in over)
            {
                mod.callback.Invoke();
            }
            RefreshScale();
        }
        void IDisposable.Dispose()
        {
            Time.timeScale = BaseTimeScale;
        }
        #endregion

        #region Private Functions
        
        private void Freeze()
        {
            foreach (var mod in _modifiers)
            {
                mod.timer.Pause();
            }
            RefreshScale();
            Configs.IsFrozenVar.Value = true;
            FreezeStateChanged?.Invoke(true);
        }
        private void Unfreeze()
        {
            foreach (var mod in _modifiers)
            {
                mod.timer.Resume();
            }
            RefreshScale();
            Configs.IsFrozenVar.Value = false;
            FreezeStateChanged?.Invoke(false);
        }
        #endregion
        private class Modifier
        {
            public Timer timer;
            public float scale;
            public Action callback;
            public float falloffTime;

            public float currentFalloff=> Mathf.InverseLerp(0, falloffTime, falloffTime + timer.ElapsedSeconds);
        }

        [Serializable]
        public class ModifierPreset
        {
            public float scale = .5f;
            public float duration = .25f;
            public float falloffStart = .8f;
        }

    }
}