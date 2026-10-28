using System;
using System.Collections.Generic;
using PointNSheep.BakuEngine.Debugging;
using UnityEngine;

namespace PointNSheep.BakuEngine.Utils
{

    public interface IInitializationBarrier
    {
        void FireWhenAvailable(Action callback);
    }
    //This needs a better name, but is a very useful helper
    public class InitializationBarrier : IInitializationBarrier, IDisposable
    {
        private bool _started;
        private int _disables;
        private Action _callbacks;

        private bool _available;

        private bool Available {
            get => _available;
            set {
                if (_available == value)
                    return;

                _available = value;
                if (value == true)
                {
                    FireAndClear();
                } else {
                    //Here do nothing       
                }
            }
        }

        private void FireAndClear()
        {
            _callbacks?.Invoke();
            _callbacks = delegate { };
        }

        public void FireWhenAvailable(Action callback)
        {
            if (!Available)
            {
                this._callbacks += callback;
            }
            else
            {
                callback.Invoke();
            }
        }
        public void OnStarted()
        {
            Debug.Assert(!_started);
            _started = true;
            RefreshAvailable();
        }
        public void AddDisable() {
            _disables++;
            RefreshAvailable();
            Debug.Log("Disable Added");
        }
        public void RemoveDisable() {
            _disables--;
            Debug.Assert(_disables >= 0);
            RefreshAvailable();
            Debug.Log("Disable Removed");
        }
        private void RefreshAvailable() {
            Available = _started && _disables == 0;
        }

        public void Dispose()
        {
            _callbacks = null;
        }
    }
}