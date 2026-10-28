//
// using PointNSheep.BakuEngine.Animation;
// using UnityEditor;
// using UnityEngine;
//
// namespace PointNSheep.BakuEngine.Editor.Animation {
//
//     [CustomEditor(typeof(VariantSpriteAnimation<>), true)]
//     public class VariantSpriteAnimationEditor : UnityEditor.Editor
//     {
//         public override void OnInspectorGUI()
//         {
//             // Draw the default inspector
//             DrawDefaultInspector();
//
//             // Sync the sprite arrays whenever the Inspector is updated
//             if (GUI.changed)
//             {
//                 var animationData = target as VariantSpriteAnimation<>;
//                 animationData.SyncSpriteArrays();
//                 EditorUtility.SetDirty(animationData);
//             }
//         }
//     }
// }
