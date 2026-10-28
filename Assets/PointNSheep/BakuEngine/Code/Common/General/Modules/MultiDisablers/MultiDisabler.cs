using System;
using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using UnityEngine.Serialization;

namespace PointNSheep.BakuEngine.MultiToggles {
    public class MultiDisabler : MonoBehaviour {
        public ToggleSetup<Count>[] toggleSetups;
        private Dictionary<string, ToggleSetup<Count>> dict;

        private void Awake() {
            dict = toggleSetups.ToDictionary(t => t.id);
            foreach (var t in toggleSetups) {
                t.OnEnabled();
            }
        }
        public void AddDisable(string id) {
            var target = dict[id];
            if (target.count.CountUp()) {
                target.SetToggles(false);
            }
        }
        public void RemoveDisable(string id) {
            var target = dict[id];
            if (target.count.CountDown()) {
                target.SetToggles(true);
            }
        }
        
        
        [Serializable]
        public class DisablerToggle : IToggle {
            public MultiDisabler target;
            public string[] ids;
            private bool fired = false;
            public void SetOn(bool value) {
                foreach (var t in ids) {
                    if (value) {
                        target.AddDisable(t);
                    } else if (fired) {
                        target.RemoveDisable(t);
                    }
                }
                
                fired = true;
            }
        }
    }


}
