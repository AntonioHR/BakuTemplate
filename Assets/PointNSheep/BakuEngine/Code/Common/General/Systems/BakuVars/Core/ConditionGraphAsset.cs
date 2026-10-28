using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.BakuVars {
    [CreateAssetMenu(menuName = Paths.ScriptableObjectAny+"Blackboards/ConditionGraphAsset")]
    public class ConditionGraphAsset : ScriptableObject {
        [SerializeReference] public GraphConditionNode node;
    }
}
