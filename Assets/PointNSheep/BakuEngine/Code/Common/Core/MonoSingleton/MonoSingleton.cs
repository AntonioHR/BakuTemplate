using System;
using UnityEngine;

namespace PointNSheep.BakuEngine.Core
{
    public abstract class MonoSingleton<T> : MonoSingleton
        where T : MonoSingleton<T>
    {
        private static T _instance;

        protected abstract Mode InstanceMode { get; }

        public static bool HasInstance => _instance != null;

        public static T Instance
        {
            get
            {
                if (_isQuitting)
                {
                    Debug.LogError("Trying to create a singleton while quitting. This is not allowed");
                    return null;
                }

                if (_instance == null || CheckSessionReset() || CheckRunReset())
                    BuildInstance();
                return _instance;
            }
        }
        private static bool CheckRunReset() {
            var mode = _instance.InstanceMode;
            
            return (_instance._runResetIndex < RunResetIndex &&
                    _instance.InstanceMode != Mode.Application  && mode != Mode.GameSession);
        }
        private static bool CheckSessionReset() {

            var mode = _instance.InstanceMode;
            return (_instance._sessionResetIndex < SessionResetIndex &&
                    (mode != Mode.Application));
        }

        private Transform TransformParent
        {
            get
            {
                CheckParentsInitialized();
                switch (InstanceMode)
                {
                    case Mode.Scene:
                        return SceneSingletonsParent;
                    case Mode.GameSession:
                        return GameSessionSingletonsParent;
                    case Mode.Application:
                        return ApplicationSingletonsParent;
                    case Mode.Run:
                        return RunSingletonsParent;
                    default:
                        throw new NotImplementedException();
                }
            }
        }

        public static void PingInstance()
        {
            if (_isQuitting)
            {
                Debug.LogError("Trying to create a singleton while quitting. This is not allowed");
                return;
            }

            if (_instance == null || CheckSessionReset() || CheckRunReset())
                BuildInstance();
        }

        private static void BuildInstance()
        {
            var obj = new GameObject();
            _instance = obj.AddComponent<T>();
            _instance._sessionResetIndex = SessionResetIndex;
            _instance._runResetIndex = RunResetIndex;

            obj.transform.parent = _instance.TransformParent;

            Debug.Log($"Created Singleton: {_instance.GetType().Name}");

            _instance.gameObject.name = $"Singleton - {_instance.GetType().Name}";
        }

        protected enum Mode
        {
            Scene,
            GameSession,
            Application,
            Run
        }
    }

    public abstract class MonoSingleton : MonoBehaviour
    {
        protected static int SessionResetIndex;
        protected static int RunResetIndex;
        protected int _sessionResetIndex;
        protected int _runResetIndex;

        protected static Transform SceneSingletonsParent { get; private set; }
        protected static Transform RunSingletonsParent { get; private set; }
        protected static Transform GameSessionSingletonsParent { get; private set; }
        protected static Transform ApplicationSingletonsParent { get; private set; }

        protected static bool _isQuitting { get; private set; }

        private void OnApplicationQuit()
        {
            _isQuitting = true;
        }

        protected static void CheckParentsInitialized()
        {
            if (SceneSingletonsParent == null)
            {
                Debug.Log("Created Singleton parent");
                var obj = new GameObject("[SINGLETONS - SCENE]");
                SceneSingletonsParent = obj.transform;
            }
            if (RunSingletonsParent == null)
            {
                var obj = new GameObject("[SINGLETONS - RUN]");
                DontDestroyOnLoad(obj);
                RunSingletonsParent = obj.transform;
            }

            if (GameSessionSingletonsParent == null)
            {
                var obj = new GameObject("[SINGLETONS - GAME]");
                DontDestroyOnLoad(obj);
                GameSessionSingletonsParent = obj.transform;
            }

            if (ApplicationSingletonsParent == null)
            {
                var obj = new GameObject("[SINGLETONS - APPLICATION]");
                DontDestroyOnLoad(obj);
                ApplicationSingletonsParent = obj.transform;
            }
        }


        public static void ResetSessionAndRun()
        {
            Debug.Log("SINGLETONS RESET");
            SessionResetIndex++;
            if (GameSessionSingletonsParent != null)
            {
                Destroy(GameSessionSingletonsParent.gameObject);
                GameSessionSingletonsParent = null;
            }
            
            ResetRun();
        }
        
        

        public static void ResetRun()
        {
            Debug.Log("RUNS RESET");
            RunResetIndex++;

            if (RunSingletonsParent != null)
            {
                Destroy(RunSingletonsParent.gameObject);
                RunSingletonsParent = null;
            }
            
            
            //Clear Scene Singletons
            if (SceneSingletonsParent != null)
            {
                Destroy(SceneSingletonsParent.gameObject);
                SceneSingletonsParent = null;
            }
        }
    }
}