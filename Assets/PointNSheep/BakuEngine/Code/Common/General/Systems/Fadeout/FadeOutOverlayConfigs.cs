using DG.Tweening;
using PointNSheep.BakuEngine.BakuVars;
using PointNSheep.BakuEngine.Common.Core;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using UnityEngine.UI;

namespace PointNSheep.BakuEngine.Fadeout
{
    [CreateAssetMenu(menuName = Paths.ScriptableObjectConfigs+"Fade Out Overlay")]
    public class FadeOutOverlayConfigs : BakuConfigs
    {
        public FlagVariable fadeOutActiveFlag;
    }
}