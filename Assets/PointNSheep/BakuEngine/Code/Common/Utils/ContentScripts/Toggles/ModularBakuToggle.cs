using UnityEngine;

namespace PointNSheep.BakuEngine.Utils {
    public class ModularBakuToggle : BakuToggleBase {

        [SerializeReference] private IToggle[] toggles;
        [SerializeReference] private IToggle[] invertedToggles;

        protected override void Init(bool state)
        {
        }

        protected override void Refresh(bool value)
        {
            foreach (var target in toggles)
            {
                target.SetOn(value);
            }
            
            foreach (var target in invertedToggles)
            {
                target.SetOn(!value);
            }

        }
    }
}
