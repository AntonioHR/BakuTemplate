using System;
using PointNSheep.BakuEngine.ObjectInspection;
using UnityEngine;

namespace PointNSheep.BakuEngine.Utils {
    [Serializable]
    public class FromInspectorSource : IGameObjectSource {
        public Inspectable inspectable;
        public GameObject Target => inspectable.Inspector.gameObject;
    }
}
