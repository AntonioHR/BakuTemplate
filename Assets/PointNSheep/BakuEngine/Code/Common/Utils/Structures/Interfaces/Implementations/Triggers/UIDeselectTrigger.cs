using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PointNSheep.BakuEngine.Utils {
    [Serializable]
    public class UISelectionClearTrigger : ITrigger {
        public void Fire() {
            EventSystem.current.SetSelectedGameObject(null);
        }
    }
}
