using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PointNSheep.Common.Utils
{
    public class StatVariable 
    {
        private float baseValue;

        private List<StatMod> modifiers = new List<StatMod>();
        private Dictionary<object, StatMod> keyedMods = new Dictionary<object, StatMod>();
        private List<StatMod> nonKeyedMods = new List<StatMod>();

        public StatVariable(float baseValue)
        {
            this.baseValue = baseValue;
            Refresh();
        }
        public float Value { get; private set; }

        public event Action Refreshed;

        public float ApplyAsModifiers(float v)
        {
            foreach (var m in modifiers)
            {
                v = m.ApplyTo(v);
            }
            return v;
        }

        public void CopyModifiersFrom(StatVariable other)
        {
            foreach (var kvp in other.keyedMods)
            {
                keyedMods[kvp.Key] = kvp.Value;
            }
            Refresh();
        }

        public void AddModifierByKey(object key, StatMod modifier)
        {
            Debug.Assert(!keyedMods.ContainsKey(key));
            keyedMods[key] = modifier;
            Refresh();
        }

        public void RemoveModifierByKey(object key)
        {
            keyedMods.Remove(key);
            Refresh();
        }

        public void AddModifier(StatMod modifier) {
            nonKeyedMods.Add(modifier);
            Refresh();
        }

        public void RemoveModifier(StatMod modifier)
        {
            nonKeyedMods.Remove(modifier);
            Refresh();
        }

        private void Refresh()
        {
            modifiers = keyedMods.Values.Concat(nonKeyedMods).OrderBy(m=>m.priority).ToList();

            Value = baseValue;
            foreach (var m in modifiers)
            {
                Value = m.ApplyTo(Value);
            }
            Refreshed?.Invoke();
        }
    }
}
