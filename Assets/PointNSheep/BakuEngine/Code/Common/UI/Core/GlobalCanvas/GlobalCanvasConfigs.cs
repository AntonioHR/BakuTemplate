using System;
using PointNSheep.BakuEngine.Common.Core;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using UnityEngine;

namespace PointNSheep.BakuEngine.UI
{
    [CreateAssetMenu(menuName = Paths.ScriptableObjectConfigs+"Global Canvas")]
    public class GlobalCanvasConfigs : BakuConfigs
    {
        public Canvas canvasPrefab;

        public CanvasConfigs defaultCanvasConfigs;

        [TableList]
        public CanvasConfigs[] canvasConfigs;

        private void OnValidate()
        {
            GlobalCanvasIdsEditorHelper._OnConfigsRefreshEditor(this);
        }

        [Serializable]
        public class CanvasConfigs
        {
            public string id;
            public int order;
            public Canvas canvasOverride;
        }
    }
}