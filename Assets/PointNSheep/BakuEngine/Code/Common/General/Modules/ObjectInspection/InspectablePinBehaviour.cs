using System;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.ObjectInspection {
    [Serializable]
    public class InspectablePinBehaviour : IBehaviour<Inspectable> {
        public GameObject[] toggles;
        private Inspectable target;
        public void Init(Inspectable target) {
            this.target = target;
            target.OnTargeted += Refresh;
            target.OnNotTargeted += Refresh;
            target.InspectStarted += Refresh;
            target.InspectFinished += Refresh;
            Refresh();
        }
        private void Refresh() {
            bool active = target.CanBeInspected && target.IsBeingTargeted && !target.IsBeingInspected;
            foreach (var obj in toggles) {
                obj.SetActive(active);
            }
        }
    }
}
