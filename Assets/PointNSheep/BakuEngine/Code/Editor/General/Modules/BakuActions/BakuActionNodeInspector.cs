using PointNSheep.BakuEngine.BakuActions;
using UnityEngine;
using XNodeEditor;

namespace PointNSheep.BakuEngine.Editor.BakuActions {
    [NodeEditor.CustomNodeEditor(typeof(BakuActionNode))]
    public class BakuActionNodeInspector : NodeEditor {
        public override void OnBodyGUI() {
            base.OnBodyGUI();
            
            if (GUILayout.Button("Refresh Animation Ids")) {
                var node = target as BakuActionNode;
                var graph = node.graph as BakuActionGraph;
                graph.RefreshAnimationRefs();
            }
        }
    }
}
