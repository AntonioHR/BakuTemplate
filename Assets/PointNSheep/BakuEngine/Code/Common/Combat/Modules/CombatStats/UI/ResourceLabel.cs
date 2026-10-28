using System;
using System.Collections.Generic;
using PointNSheep.BakuEngine.Utils;
using TMPro;
using TriInspector;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace PointNSheep.BakuEngine.Combat.CombatStats
{
    public class ResourceLabel : MonoBehaviour
    {
        public bool setByInspector = false;
        [ShowIf(nameof(setByInspector))]
        [SerializeReference][SerializeField] private IResourceRef resourceRef;
        
        public IResource resource { get; set; }
        public List<TextMeshProUGUI> targets;
        public string format = "{0}/{1}";
        public bool asInteger = true;
        

        private void Start() {
            
            if (setByInspector)
                resource = resourceRef.GetResource();
            
            Debug.Assert(resource != null);
            
            resource.CurrentChanged += RefreshCurrent;
            resource.MaxChanged += RefreshMax;
            
            RefreshMax(resource);
            RefreshCurrent(resource);
        }

        private void OnDestroy()
        {
            resource.CurrentChanged -= RefreshCurrent;
            resource.MaxChanged -= RefreshMax;
        }
        
        private void RefreshCurrent(IResource _) {
            Refresh();
        }
        private void Refresh() {
            foreach (TextMeshProUGUI target in targets)
            target.text = asInteger ? 
                string.Format(format, Mathf.FloorToInt(resource.Current), Mathf.FloorToInt(resource.Max)) : 
                string.Format(format, resource.Current, resource.Max);
        }
        private void RefreshMax(IResource _) {
            Refresh();
        }

    }
}
