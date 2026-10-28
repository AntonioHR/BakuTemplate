using System;
using System.Linq;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using UnityEngine;
using UnityEngine.Serialization;

namespace PointNSheep.Tweens {
    [DeclareFoldoutGroup("Effect")]
    [DeclareFoldoutGroup("Timing")]
    [DeclareFoldoutGroup("Targets")]
    public abstract class FlashFadeGenericBase<T> : MonoBehaviour
    {
        [GroupNext("Timing")]
        public float delay;
        [FormerlySerializedAs("upTime")]
        public float timeAtUp = .2f;
        [FormerlySerializedAs("fadeTime")]
        public float timeToDown = .5f;
        [FormerlySerializedAs("interval")]
        public float timeAtDown = .5f;
        [FormerlySerializedAs("fadeBackTime")]
        public float timeToUp = 0;
        [GroupNext("Targets")]
        public T target;
        public T[] extraTargets;

        [GroupNext("Effect")]
        public float downValue = 0;
        public float upValue = 1;

        public enum EndValue{ Up, Down, Custom }
        public EndValue endValue;
        [ShowIf(nameof(endValue), nameof(_DebugShowCustom))]
        public float customEndValue;
        private bool _DebugShowCustom => endValue == EndValue.Custom;
        
        
        private float _curr;
        private Timer _timer;
        private float _stopTime = float.PositiveInfinity;
        private float Period => timeAtDown + timeAtUp + timeToDown + timeToUp;

        // Start is called before the first frame update
        void Awake()
        {
            if (target == null)
                target = GetComponent<T>();
        }
        public void SetFlashValue(float value)
        {
            SetLerp(value);
        }
        public void FlashOnce()
        {
            FlashFor(Period);
        }
        public void FlashFor(float seconds)
        {
            enabled = false;
            _stopTime = seconds;
            enabled = true;
        }
        private void OnEnable()
        {
            _timer = Timer.CreateWithCountdown(delay);
        }
        private void OnDisable()
        {
            //If was blinking temporarily, that blink is cancelled
            if (_stopTime < float.PositiveInfinity)
                enabled = false;

            _stopTime = float.PositiveInfinity;
            Refresh(GetEndValue());
        }
        private float GetEndValue() {
            switch (endValue) {

                case EndValue.Up:
                    return upValue;
                case EndValue.Down:
                    return downValue;
                case EndValue.Custom:
                    return customEndValue;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private void Update()
        {
            if (_timer.ElapsedSeconds < 0)
                return;

            float t = _timer.ElapsedSeconds % Period;
            float toUpStart = timeAtUp + timeToDown + timeAtDown;

            //Start at up going down, then return
            if (t <= toUpStart)
                SetLerp(1 - Mathf.InverseLerp(timeAtUp, timeAtUp + timeToDown, t));
            else
                SetLerp(Mathf.InverseLerp(toUpStart, Period, t));
            if (_timer.ElapsedSeconds > _stopTime)
            {
                enabled = false;
            }
        }

        //Up is 0, Down is 1
        private void SetLerp(float t)
        {
            this._curr = t;
            float value = Mathf.Lerp(downValue, upValue, t);
            Refresh(value);
        }
        private void Refresh(float value) {
            foreach (var r in extraTargets.Prepend(target)) {
                Refresh(r, value);
            }
        }
        protected abstract void Refresh(T r, float value);
    }

}
