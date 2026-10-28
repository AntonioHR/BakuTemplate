using System;

namespace PointNSheep.BakuEngine.Utils
{
    public delegate void VariableChangeCallback<in T>(T previousValue, T newValue);
    public struct Observable<T> : IDisposable
    {

        private T _value;
        private VariableChangeCallback<T> _changeCallback;
        private Action<T> _newValueCallback;

        public T Value
        {
            get => _value;
            set => SetValue(value);
        }

        
        public bool SetValue(T value, out T previous) {
            previous = _value;
            return SetValue(value);
        }
        public bool SetValue(T value) {
            if (Equals(_value, value))
                return false;
            var prev = _value;
            _value = value;
            _changeCallback?.Invoke(prev, _value);
            _newValueCallback?.Invoke(_value);
            return true;
        }

        public void SetValueWithoutCallback(T value)
        {
            _value = value;
        }
        
        public void SetValueForcingCallback(T value) {
            var prev = _value;
            _value = value;
            _changeCallback?.Invoke(prev, value);
        }

        public void AddListener(VariableChangeCallback<T> callback)
        {
            _changeCallback += callback;
        }
        public void AddListener(Action<T> callback)
        {
            _newValueCallback += callback;
        }
        public void RemoveListener(VariableChangeCallback<T> callback)
        {
            _changeCallback -= callback;
        }
        public void RemoveListener(Action<T> callback)
        {
            _newValueCallback -= callback;
        }

        public Observable(T startingValue, VariableChangeCallback<T> changeCallback, bool fireNow = false)
        {
            _value = startingValue;
            _changeCallback = changeCallback;
            _newValueCallback = delegate { };
            if(fireNow)
                _changeCallback?.Invoke(default(T), startingValue);
        }
        public Observable(T startingValue):this(startingValue, delegate { }, fireNow:false)
        {
        }

        public static Observable<T> Default => new Observable<T>(default, delegate { }, fireNow: false);
        public void Dispose()
        {
            _changeCallback = null;
            _newValueCallback = null;
        }
    }
}