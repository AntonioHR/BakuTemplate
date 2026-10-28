using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.UI.SelectionEffects {
    public class ModularToggleSelectionEffect : SelectionEffect {
        public bool invert;
        [SerializeReference] public IToggle[] toggles;
        protected override void OnApply(bool selected) {
            foreach (var t in toggles) {
                t.SetOn(selected ^ invert);
            }
        }
    }
}
