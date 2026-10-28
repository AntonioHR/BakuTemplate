using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject;

namespace PointNSheep.Common.Utils
{
    public class BuffHolder : MonoBehaviour {
        [Inject]
        private DiContainer _container;
        public event Action BuffsChanged;
        private readonly Dictionary<IBuffPreset, List<BuffInstance>> _activeBuffs = new Dictionary<IBuffPreset, List<BuffInstance>>();

        private readonly List<BuffInstance> _allBuffs = new List<BuffInstance>();
        public IEnumerable<BuffInstance> AllBuffs => _allBuffs.AsReadOnly();
        
        public void AddBuff(BuffAsset buff) {
            if(_activeBuffs.TryGetValue(buff, out List<BuffInstance> instances))
            {
                if (!instances.Any()) {
                    AddAsNewInstance();
                } else {
                    switch (buff.StackingMode) {

                        case BuffStackingMode.MultipleInstances:
                            AddAsNewInstance();
                            break;
                        case BuffStackingMode.SingleStacking:
                            Debug.Assert(instances.Count == 1);
                            instances[0].AddInstanceCounter();
                            instances[0].Reset();
                            break;
                        default:
                            throw new ArgumentOutOfRangeException();
                    }
                }
            } else {
                instances = new List<BuffInstance>();
                _activeBuffs[buff] = instances;
                AddAsNewInstance();
            }
            void AddAsNewInstance() {
                var instance = buff.GenerateInstance(this, _container);
                instances.Add(instance);
                _allBuffs.Add(instance);
                instance.Activate();
                instance.CheckCritical();
                BuffsChanged?.Invoke();
                instance.AfterActive();
            }
        }
        public void RemoveBuff(IBuffPreset buff, bool removeByInstance = false)
        {
            RemoveBuff(buff, true, removeByInstance);
        }

        private void RemoveBuff(IBuffPreset buff, bool fireEvent, bool checkInstanceCounter, BuffInstance instance = null)
        {

            List<BuffInstance> instances;
            bool hasBuffList = _activeBuffs.TryGetValue(buff, out instances);
            Debug.Assert(hasBuffList && instances.Any());

            if (buff.StackingMode == BuffStackingMode.SingleStacking) {
                var singleInstance = instances.First();
                bool shouldRemove = !checkInstanceCounter || singleInstance.RemoveInstanceCounter();

                if (shouldRemove) {
                    singleInstance.Deactivate();
                    _allBuffs.Remove(singleInstance);
                    _activeBuffs.Remove(buff);
                    if(fireEvent)
                        BuffsChanged?.Invoke();
                }
            } else {
                instance = instance ?? instances.FirstOrDefault();

                if (instance != null) {
                    instance.Deactivate();
                    _allBuffs.Remove(instance);
                    instances.Remove(instance);
                    if (fireEvent)
                        BuffsChanged?.Invoke();
                }
            }
        }

        private void Update() {

            var toRemove = new List<BuffInstance>();
            bool removedAny = false;
            foreach (var buff in _allBuffs) {
                if (buff.RemainingTime <= 0) {
                    removedAny = true;
                    toRemove.Add(buff);
                } else {
                    buff.CheckCritical();
                }
            }

            foreach (var buff in toRemove) {
                RemoveBuff(buff.Preset, fireEvent: false, checkInstanceCounter: true, instance: buff);
            }
            
            if(removedAny)
            {
                BuffsChanged?.Invoke();
            }
        }


    }
}
