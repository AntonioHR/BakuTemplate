using PointNSheep.BakuEngine.Utils;
using UnityEditor;

namespace PointNSheep.BakuEngine.Editor.Utils
{
    [CustomEditor(typeof(PropagateSpriteSize))]
    public class PropagateSpriteSizeInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            var behaviour = (target as PropagateSpriteSize);
            if (Selection.activeGameObject == behaviour.gameObject)
            {
                behaviour.Refresh();
            }
        }
        private void OnSceneGUI()
        {
        }
    }
}