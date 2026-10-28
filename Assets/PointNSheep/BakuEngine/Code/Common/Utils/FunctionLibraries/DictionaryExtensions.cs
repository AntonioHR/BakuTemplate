using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PointNSheep.BakuEngine.Utils {
    public static class DictionaryExtensions {
        
        public static T Get<T>(this Dictionary<string, object> dict, string id) => (T)dict[id];
        
        public static T GetOrAdd<T>(this Dictionary<string, object> dict, string id, T defaultValue)
        {
            if (dict.TryGetValue(id, out object result))
            {
                return (T)result;
            }
            else
            {
                dict[id] = defaultValue;
                return defaultValue;
            }
        }
        
        public static TResult GetOrAdd<TKey, TResult>(this IDictionary<TKey, TResult> dict, TKey id, TResult defaultValue)
        {
            if (dict.TryGetValue(id, out TResult result))
            {
                return result;
            }
            else
            {
                dict[id] = defaultValue;
                return defaultValue;
            }
        }
        
        public static TResult GetOrAdd<TKey, TResult>(this IDictionary<TKey, TResult> dict, TKey id, Func<TResult> defaultValueFunction)
        {
            if (dict.TryGetValue(id, out TResult result))
            {
                return result;
            }
            else
            {
                var value = defaultValueFunction();
                dict[id] = value;
                return value;
            }
        }
        public static T GetByType<T>(this Dictionary<string, object>dict) {
            return (T)dict[typeof(T).Name];
        }
        public static void SetByType<T>(this Dictionary<string, object>dict, T value) {
            dict[typeof(T).Name] = value;
        }
        
        public static void SetByType(this Dictionary<string, object>dict, object value, Type type) {
            dict[type.Name] = value;
        }
        
        
        public static T GetByTypeOrComponent<T>(this Dictionary<string, object>dict, GameObject gameObject, bool addComponentToDict = true) {
            T result;
            if (dict.TryGetValue(typeof(T).Name, out object objResult)) {
                result = (T)objResult;
            } else {
                result = gameObject.GetComponent<T>();
                if(addComponentToDict)
                    dict.SetByType<T>(result);
            }
            return result;
        }
        
        
        
        public static Vector3 GetPos(this Dictionary<string, object>dict, string id) {

            var obj = dict[id];
            Transform asTransf = obj as Transform;
            if(asTransf != null)
                return asTransf.position;
            if (obj is Vector3) {
                return (Vector3)obj;
            }
            if(obj is Vector2)
                return (Vector2) obj;

            throw new InvalidOperationException();
        }
        
        
        public static Dictionary<TAsset, TInstance> SafeBuildStateByAssetDictionary<TAsset, TKey, TSave, TInstance>(
            this IReadOnlyDictionary<TKey, TSave> saveData, IReadOnlyDictionary<TKey, TAsset> assets, 
            Func<TSave, TAsset, TInstance> instanceFunction, Func<TAsset, TInstance> emptyInstanceFunction = null)
        {
            Dictionary<TAsset, TInstance> result =
                emptyInstanceFunction != null
                    ? assets.ToDictionary(kvp => kvp.Value, kvp => emptyInstanceFunction(kvp.Value))
                    : new Dictionary<TAsset, TInstance>(saveData.Count);
            foreach (var (key, save) in saveData)
            {
                if (assets.TryGetValue(key, out var asset))
                {
                    result[asset] = instanceFunction(save, asset);
                }
                else
                {
                    Debug.LogError($"No asset found for key: {key}");
                }
            }
            return result;
        }
        public static Dictionary<TKey, TSave> SafeBuildStateByKeyDictionary<TAsset, TKey, TSave>(
            this IReadOnlyDictionary<TAsset, TSave> data, IReadOnlyDictionary<TAsset, TKey> keys)
        {
            return data.SafeBuildStateByKeyDictionary(keys, x => x);
        }
        public static Dictionary<TKey, TSave> SafeBuildStateByKeyDictionary<TAsset, TKey, TSave, TInstance>(
            this IReadOnlyDictionary<TAsset, TInstance> data, IReadOnlyDictionary<TAsset, TKey> keys, Func<TInstance, TSave> saveFunction)
        {
            var result = new Dictionary<TKey, TSave>(data.Count);
            foreach (var (asset, state) in data)
            {
                if (keys.TryGetValue(asset, out var key))
                {
                    result[key] = saveFunction(state);
                }
                else
                {
                    Debug.LogError($"No asset found for key: {asset}");
                }
            }
            return result;
        }
    }
}
