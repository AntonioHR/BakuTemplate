using System;
using UnityEngine;

namespace PointNSheep.BakuEngine.Utils
{
    public class Timer
    {
        #region State enum

        public enum State { Stopped, Active, Paused }

        #endregion
        
        public enum TimeMode { Regular, Real, Fixed }
        float _pauseElapsed;
        private float _startTime;
        private State _state = State.Stopped;
        private TimeMode timeMode = TimeMode.Regular;
        private float _countdownDuration;
        private Timer(TimeMode timeMode = TimeMode.Regular) { 
            this.timeMode = timeMode;
        }

        public float ElapsedSeconds 
        { 
            get 
            {
                switch (_state)
                {
                    case State.Active:
                        return _pauseElapsed + currentTime - _startTime;
                    case State.Stopped:
                        return 0;
                    case State.Paused:
                        return _pauseElapsed;
                    default:
                        throw new System.NotImplementedException();
                }
            } 
        }


        public bool IsRunning => _state == State.Active;
        public bool Stopped => !IsRunning;

        public bool CountdownOver => ElapsedSeconds >= 0;
        public bool HasCountdown => !CountdownOver;
        public float? CountdownAlpha => _countdownDuration > 0 ? Mathf.Clamp01((ElapsedSeconds + _countdownDuration) / _countdownDuration) : null;
        private float currentTime {
            get {
                switch (timeMode) {

                    case TimeMode.Regular:
                        return Time.time;
                    case TimeMode.Real:
                        return Time.realtimeSinceStartup;
                    case TimeMode.Fixed:
                        return Time.fixedTime;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }
        }
        public double CountdownRemaining => Mathf.Clamp(-ElapsedSeconds, 0, float.PositiveInfinity);
        public TimeSpan ToTimespan => TimeSpan.FromSeconds(ElapsedSeconds);

        private void Start()
        {
            Restart();
        }
        public void Resume()
        {
            Debug.Assert(_state == State.Paused, "Can only resume when paused");
            _state = State.Active;
            _startTime = currentTime;
        }
        public void Pause()
        {
            Debug.Assert(_state == State.Active, "Can only pause when active");
            _pauseElapsed = ElapsedSeconds;
            _state = State.Paused;
        }

        public void Restart()
        {
            _state = State.Active;
            _pauseElapsed = 0;
            _startTime = currentTime;
        }
        public void StartCountdown(float duration)
        {
            _state = State.Active;
            _pauseElapsed = 0;
            _startTime = currentTime + duration;
            _countdownDuration = duration;
        }
        

        private void ResetTo(float elapsed)
        {
            _state = State.Active;
            _startTime = currentTime - elapsed;
            _pauseElapsed = 0;
            _countdownDuration = 0;
        }

        public void ClearAndStop()
        {
            _state = State.Stopped;
            _pauseElapsed = 0;
        }

        public static Timer CreateAndStart(TimeMode timeMode = TimeMode.Regular)
        {
            var result = new Timer(timeMode);
            result.Start();
            return result;
        }

        public static Timer CreateStopped(TimeMode timeMode = TimeMode.Regular)
        {
            return new Timer(timeMode);
        }

        public static Timer CreateWithInfiniteElapsed()
        {
            var result = new Timer();
            result._state = State.Active;
            result._startTime = float.NegativeInfinity;
            return result;
        }

        public static Timer CreateWithCountdown(float duration, TimeMode timeMode = TimeMode.Regular)
        {
            var result = new Timer(timeMode);
            result.StartCountdown(duration);
            return result;
        }

        public static Timer CreateWithElapsed(float elapsed, TimeMode timeMode = TimeMode.Regular)
        {
            var result = new Timer(timeMode);
            result.ResetTo(elapsed);
            return result;
        }
    }
}