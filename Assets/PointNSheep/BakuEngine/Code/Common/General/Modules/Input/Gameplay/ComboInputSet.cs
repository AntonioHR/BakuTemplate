using System;
using PointNSheep.BakuEngine.IdSets;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PointNSheep.BakuEngine.Input {
    [CreateAssetMenu(menuName = "Common/Input/InputSet")]
    public class ComboInputSet : ScriptableObject, IIdSetSource {

        public const string ProviderId = "input";
        private void OnValidate() {
            RebuildIds();
        }
        private void OnEnable() {
            RebuildIds();
        }
        private void RebuildIds() {

            ids = new string[entries.Length];
            for (int i = 0; i < entries.Length; i++) {
                ids[i] = entries[i].id;
            }
        }
        public Entry[] entries;
        private string[] ids;

        [Serializable]
        public class Entry {
            public string id;
            public InputActionReference inputAction;
        }

        public string[] GetIds() {
            return ids;
        }
    }
}
