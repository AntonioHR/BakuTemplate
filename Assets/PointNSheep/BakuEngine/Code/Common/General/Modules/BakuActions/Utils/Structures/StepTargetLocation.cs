using System;
using PointNSheep.BakuEngine.Blackboards;
using PointNSheep.BakuEngine.Combat.ObjectBlackboard;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using Object = System.Object;

namespace PointNSheep.BakuEngine.BakuActions {
    [Serializable]
    public class StepTargetLocation  {
        public enum Mode {
            LocalDictionary, SceneDictionary
        }

        public Mode mode = Mode.LocalDictionary;
        public string id;
        public T Find<T>(BakuActionsRunner runner) {
            var blackboardComponent = FindBlackboard(runner);

            if (string.IsNullOrEmpty(id)) {
                if (typeof(T) == typeof(GameObject)) {
                    return (T)(Object)blackboardComponent.gameObject;
                } else {
                    return blackboardComponent.Blackboard.GetByTypeOrComponent<T>(blackboardComponent.gameObject);
                }
            } else {
                var obj = blackboardComponent.Blackboard[id];

                if (obj is T)
                    return (T) obj;
                else if(obj is GameObject go) {
                    return go.GetComponent<T>();
                }
                else if (obj is MonoBehaviour mb) {
                    if (typeof(T) == typeof(GameObject)) {
                        return (T)(Object)mb.gameObject;
                    } else if (typeof(T).IsSubclassOf(typeof(MonoBehaviour))) {
                        return mb.gameObject.GetComponent<T>();
                    }
                }
                throw new Exception($"Invalid Target {obj}");
            }
        }
        private BlackboardComponent FindBlackboard(BakuActionsRunner runner) {
            switch (mode) {
                case Mode.LocalDictionary:
                    return runner.BlackboardComponent;
                case Mode.SceneDictionary:
                    //TODO Find a way to do scene blackboard for baku actions
                    throw new NotImplementedException();
                    // return MonoScene.Current.sceneBlackboard;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }
}
