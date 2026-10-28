using System;
using PointNSheep.BakuEngine.Utils;
using TMPro;
using TriInspector;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace PointNSheep.BakuEngine.Combat.CombatStats
{
    public class ResourceBar : MonoBehaviour {
        public bool updateEveryFrame = false;
        public bool setByInspector = false;
        [ShowIf(nameof(setByInspector))]
        [SerializeReference][SerializeField] private IResourceRef resourceRef;
        [SerializeReference][SerializeField] private IBehaviour<ResourceBar>[] behaviours;
        
        [SerializeReference][SerializeField] private IToggle[] reloadToggles;
        public IResource resource { get; set; }

        [SerializeReference] private IScaler[] capacityScalingBehaviours;
        [SerializeReference] private IScaler[] valueScalingBehaviours;
        
        public bool autoScaleOnReload = false;
        

        private void Start() {
            
            if (setByInspector)
                resource = resourceRef.GetResource();
            
            Debug.Assert(resource != null);
            
            resource.CurrentChanged += RefreshCurrent;
            resource.MaxChanged += RefreshMax;
            resource.ReloadChanged += RefreshReloading;
            
            RefreshMax(resource);
            RefreshCurrent(resource);
            behaviours.InitBehaviours(this);
        }
        private void Update() {
            if (autoScaleOnReload && resource.IsReloading) {
                RefreshCurrent(resource.ReloadAlpha * resource.Max);
            } else if (updateEveryFrame) {
                RefreshCurrent(resource.Current);
            }
        }
        private void OnDestroy()
        {
            resource.CurrentChanged -= RefreshCurrent;
            resource.MaxChanged -= RefreshMax;
            resource.ReloadChanged -= RefreshReloading;
        }
        private void RefreshReloading(bool value) {
            foreach (var toggle in reloadToggles) {
                toggle.SetOn(value);
            }
        }

        
        private void RefreshCurrent(IResource _) {
            if (autoScaleOnReload  && resource.IsReloading) {
                return;
            }
            RefreshCurrent(resource.Current);
        }
        private void RefreshCurrent(float value) {

            foreach (var scaling in valueScalingBehaviours) {
                scaling.Refresh(value);
            }
        }
        private void RefreshMax(IResource _)
        {
            foreach (var scaling in capacityScalingBehaviours) {
                scaling.Refresh(resource.Max);
            }
        }

    }
}