using System;
using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.Combat.Hittables {
    [CreateAssetMenu(menuName = "Common/Combat/Hittables Layer Setup")]
    public class TeamToLayerSetup : ScriptableObject {

        public Dictionary<Hitter.Teams, int> layersDict;

        [SerializeField]
        private Entry[] entries;

        private void OnEnable() {
            layersDict = entries.ToDictionary(e => e.teams, e=> e.layer.LayerMaskToLayer());
        }

        [Serializable]
        public class Entry {
            public Hitter.Teams teams;
            public LayerMask layer;
        }
    }
}
