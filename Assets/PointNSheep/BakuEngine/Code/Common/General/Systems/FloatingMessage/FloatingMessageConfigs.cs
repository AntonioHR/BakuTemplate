using PointNSheep.BakuEngine.Common.Core;
using PointNSheep.BakuEngine.Utils;
using TMPro;
using UnityEngine;

namespace PointNSheep.BakuEngine.FloatingMessage {
    [CreateAssetMenu(menuName = Paths.ScriptableObjectConfigs+"Floating Messages")]
    public class FloatingMessageConfigs : BakuConfigs {
        public GameObject messageContainerPrefab;
        public TextMeshProUGUI messagePrefab;
        public TextMeshProUGUI globalMessagePrefab;
        public float upMovement = 50;
        public float appearTime = .5f;
        public float stayTime = 1;
        public float hideTime = .5f;
        public string canvasId = "system";
    }
}
