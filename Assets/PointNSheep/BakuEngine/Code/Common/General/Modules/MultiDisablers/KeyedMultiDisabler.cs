using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.MultiToggles {
    public class KeyedMultiDisabler : MonoBehaviour {
        public ToggleSetup<KeyedCount>[] toggleSetups;
        private Dictionary<string, ToggleSetup<KeyedCount>> dict;

        private void Awake() {
            dict = toggleSetups.ToDictionary(t => t.id);
            foreach (var t in toggleSetups) {
                t.OnEnabled();
            }
        }
        public void AddDisable(string id, object key) {
            var target = dict[id];
            if (target.count.Add(key)) {
                target.SetToggles(true);
            }
        }
        public void RemoveDisable(string id, object key) {
            var target = dict[id];
            if (target.count.Remove(key)) {
                target.SetToggles(false);
            }
        }
    }
}
