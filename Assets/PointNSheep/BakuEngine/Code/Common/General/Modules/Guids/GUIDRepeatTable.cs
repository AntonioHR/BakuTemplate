using System;
using System.Collections.Generic;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using UnityEngine;

namespace PointNSheep.BakuEngine.Guids
{
    [CreateAssetMenu(menuName = "Common/Debug/GUID Repeat Table")]
    public class GUIDRepeatTable : ScriptableObject
    {
        public List<Entry> entries = new List<Entry>();
        [Serializable]
        public class Entry
        {
            public string guid;
            public string scene;
            public string gameObjName;
        }

        [Button]
        public void Verify()
        {
            var dict = new Dictionary<string, Entry>();

            foreach (var e in entries)
            {
                if (!dict.TryAdd(e.guid, e) && dict[e.guid].scene != e.scene)
                {
                    Debug.LogError($"Repeat GUID: guid{e.guid} is in {e.scene} and {dict[e.guid].scene} (Object Name {e.gameObjName})".WithColor(Color.red));
                }
            }
        }

        public void AddFrom(GuidObject guidObject)
        {
            var gameObject = guidObject.gameObject;
            entries.Add(new Entry()
            {
                gameObjName = gameObject.name,
                guid = guidObject.objID,
                scene = gameObject.scene.name
            });
        }
    }
}