using System;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using UnityEngine;
using UnityEngine.UIElements;

namespace PointNSheep.BakuEngine.MultiToggles {
    [Serializable]
    public class ToggleSetup<T> where T : new() {
        public string id;
        public bool invert;
        public bool fireFirstEnable;
        [SerializeReference]
        public IToggle[] toggles;
        [NonSerialized]
        public T count = new T();
        
        [ShowInInspector, ReadOnly]
        public bool ToggleState { get; private set; }
        public void SetToggles(bool value) {
            ToggleState = value ^ invert;
            foreach (var t in toggles) {
                t.SetOn(value ^ invert);
            }
        }
        public void OnEnabled() {
            if(fireFirstEnable)
                SetToggles(true);
        }
    }
}
