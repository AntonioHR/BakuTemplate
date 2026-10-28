using System.Collections;
using System.Collections.Generic;
using PointNSheep.BakuEngine.BakuVars;
using UnityEngine;
using Yarn.Unity;
using UnityEngine.InputSystem;

namespace PointNSheep.Common.Dialogue
{
    [CreateAssetMenu(menuName = "Bloodless/Settings/Dialogue Manager")]
    public class DialogueManagerSettings : ScriptableObject
    {
        //Inspector Variables
        public DialogueRunner runner;

        public GameObject boxParentPrefab;
        // public DialogueBox boxPrefab;
        public Vector2 boxOffset;
        public InputActionReference[] nextInputs;

        public YarnProject project;
        public string paletteTextColorID = "$color_highlight";
        public string canvasId = "dialogue";

        //Public Properties

        //Public Functions

        #region Private Functions
        #endregion

        #region Private Properties
        #endregion

        #region Private Variables
        #endregion
    }
}