using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using PointNSheep.BakuEngine.BakuVars;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PointNSheep.BakuEngine.Blackboards
{
    public class ScopedBlackboard : IDisposable
    {
        
        #region Fields and Properties
        private readonly Blackboard[] _blackboards = new Blackboard[4];
        private Dictionary<string, Action<object>> _listeners;
        private Blackboard SceneBlackboard => _blackboards[0];
        private Blackboard EphemeralBlackboard => _blackboards[1];
        private Blackboard GameBlackboard { get => _blackboards[2]; set => _blackboards[2] = value; }
        private Blackboard SystemBlackboard => _blackboards[3];
        #endregion

        #region Constructor and Initialization
        public ScopedBlackboard(Blackboard gameBlackboardState = null)
        {
            GameBlackboard = gameBlackboardState;
            InitializeBlackboards();
            InitializeListeners();

            SceneManager.sceneLoaded += OnSceneLoad;
            SceneManager.sceneUnloaded += OnSceneUnload;
        }
        private void InitializeBlackboards()
        {
            for (int i = 0; i < _blackboards.Length; i++)
            {
                _blackboards[i] ??= new Blackboard();
            }
        }
        private void InitializeListeners()
        {
            _listeners = new Dictionary<string, Action<object>>();
        }
        public void Dispose()
        {
            SceneManager.sceneLoaded -= OnSceneLoad;
            SceneManager.sceneUnloaded -= OnSceneUnload;
        }
        #endregion
        
        #region Public API
        public Blackboard GetPersistentGameState() => GameBlackboard;
        public void OnProgressLost()
        {
            EphemeralBlackboard.Clear();
            GameBlackboard.MergeInto(EphemeralBlackboard);
        }
        public void OnProgressSaved()
        {
            EphemeralBlackboard.Clear();
            EphemeralBlackboard.MergeInto(GameBlackboard);
        }
        #endregion
        
        #region Listener Methods
        public void AddListener(string id, Action<object> callback)
        {
            if (_listeners.ContainsKey(id))
            {
                _listeners[id] += callback;
            }
            else
            {
                _listeners.Add(id, callback);
            }
        }
        public void RemoveListener(string id, Action<object> callback)
        {
            _listeners[id] -= callback;
        }
        #endregion

        #region Value Access Methods
        public T GetValueOrCreateDefault<T>(string id, BlackboardScope scope, T defaultValue, bool getBiggerScopeOnly = true, bool disableCloning = false)
        {
            T value;
            try
            {
                if (getBiggerScopeOnly)
                {
                    value = GetValueOnThisScopeOrBigger<T>(id, scope);
                }
                else
                {
                    value = GetValue<T>(id);
                }
            }
            catch (KeyNotFoundException)
            {
                value = defaultValue;
                SetValue(id, value, scope, disableCloning);
            }

            return value;
        }
        public T GetValue<T>(string id, BlackboardScope scope) => (T)GetValue(id, scope);
        public object GetValue(string id, BlackboardScope scope)
        {
            return _blackboards[(int)scope][id];
        }
        public T GetValue<T>(string id) 
        {
            for (int i = 0; i < _blackboards.Length; i++)
            {
                var b = _blackboards[i];
                if (b.TryGetValue(id, out var value))
                {
                    VerifyValue<T>(id, b);
                    return(T) value;
                }
            }

            throw new KeyNotFoundException();
        }
        public T GetValueOnThisScopeOrBigger<T>(string id, BlackboardScope startingScope)
        { 
            for (int i = (int)startingScope; i < _blackboards.Length; i++)
            {
                var b = _blackboards[i];
                if (b.ContainsKey(id))
                {
                    VerifyValue<T>(id, b);
                    return (T)b[id];
                }
            }

            throw new KeyNotFoundException();
        }
        public void SetValue(string id, object value, BlackboardScope scope, bool disableCloning = false)
        {
            _blackboards[(int)scope][id] = value;
            if (value != null && value.GetType().IsByRef)
            {
                Debug.LogWarning("You're saving a byref type in a blackboard, this means changes to the original will affect the blackboard. Consider making it ICloneable or a struct");
            }
            if (_listeners.ContainsKey(id))
                _listeners[id]?.Invoke(value);
        }
        #endregion

        #region Helper Methods
        private static void VerifyValue<T>(string id, Blackboard b)
        {
            Debug.Assert(!string.IsNullOrEmpty(id), "Null GUID In Object");
            if (b[id] == null)
                return;

            Type t = b[id].GetType();
            if (b[id] is long)
            {
                b[id] = (int)(long)b[id];
            }

            if (b[id] is double)
            {
                b[id] = (float)(double)b[id];
            }
            JObject unparsed = b[id] as JObject;
            if (unparsed != null)
            {
                T parsed = unparsed.ToObject<T>();
                b[id] = parsed;
            }
        }
        private void OnSceneUnload(Scene arg0)
        {
            SceneBlackboard.Clear();
        }
        private void OnSceneLoad(Scene arg0, LoadSceneMode arg1)
        {
        }
        #endregion

    }

}