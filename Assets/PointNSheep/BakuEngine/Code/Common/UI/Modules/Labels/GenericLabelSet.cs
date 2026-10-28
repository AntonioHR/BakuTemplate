using System;
using PointNSheep.BakuEngine.Utils;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PointNSheep.BakuEngine.UI.Labels
{
    public class GenericLabelSet : MonoBehaviour
    {

        public GenericDictionary<string, TextMeshProUGUI> labels;
        public GenericDictionary<string, Image> icons;
        public GenericDictionary<string, GameObject> boolToggles;
        public GenericDictionary<string, GameObject> presenceToggles;

        [SerializeReference] public Refresher[] refreshers;
        
        private IBehaviour<GenericLabelSet>[] behaviours;
        private Type type;

        public void Refresh(object item)
        {
            type = item?.GetType();
            
            foreach (var label in labels)
            { 
                string id = label.Key;
                string text = GetData(id, item)?.ToString();
                label.Value.text = text;
            }
            
            foreach (var icon in icons)
            {
                string id = icon.Key;
                Sprite sprite = GetData(id, item) as Sprite;
                icon.Value.sprite = sprite;
            }
            foreach (var toggle in boolToggles)
            {
                string id = toggle.Key;
                bool? active = GetData(id, item) as bool?;
                toggle.Value.gameObject.SetActive(active ?? false);
            }
            foreach (var toggle in presenceToggles)
            {
                string id = toggle.Key;
                bool present = GetData(id, item) != null;
                toggle.Value.gameObject.SetActive(present);
            }
            foreach (var refresher in refreshers) {
                refresher.Refresh(item);
            }
        }
        
    
        private object GetData(string id, object item) {
            if (item == null)
                return null;
            
            id = id.TrimStart('-');

            var prop = type.GetProperty(id);
            var field = type.GetField(id);
            
            if (prop != null)
                return prop.GetValue(item, null);
            else if (field != null)
                return field.GetValue(item);
            
            return null;
        }
    }


}