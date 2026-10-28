using UnityEngine;

namespace PointNSheep.BakuEngine.Utils
{
    public class ComponentBakuToggle : BakuToggleBase
    {

        public MonoBehaviour[] components;
        
        public MonoBehaviour[] invertedComponents;

        protected override void Init(bool state)
        {
        }

        protected override void Refresh(bool value)
        {
            foreach (var target in components)
            {
                target.enabled = value;
            }
            
            foreach (var target in invertedComponents)
            {
                target.enabled = !value;
            }

        }
    }
}