using System;
using System.Collections.Generic;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.Guids
{
    public abstract class GUIDAssetDatabase<T> : ScriptableObject where T:ScriptableObject
    {
        public GenericDictionary<string, T> allItems;

        public T this[string id] => allItems[id];
        
        public Dictionary<T, TResult> BuildInstancesFromSave<TSaveData, TResult>(IReadOnlyDictionary<string, TSaveData> saveData, Func<TSaveData, T, TResult> entryGenerator, Func<T, TResult> emptyInstanceGenerator = null)
        {
            Debug.Assert(saveData!= null, $"Save data is null for {this.GetType().Name}");
            return saveData.SafeBuildStateByAssetDictionary(this.allItems, entryGenerator, emptyInstanceGenerator);
        }
    }
}