using PointNSheep.BakuEngine.BakuVars;
using PointNSheep.BakuEngine.Common.Core;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.UI.Focus
{
    [CreateAssetMenu(menuName = Paths.ScriptableObjectConfigs+"Focus")]
    public class FocusConfigs : BakuConfigs
    {
        public FlagVariable hasTargetVar;
    }
}