using PointNSheep.BakuEngine.BakuVars;
using PointNSheep.BakuEngine.Common.Core;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.TimeManipulation
{
    [CreateAssetMenu(menuName ="BakuEngine/Configs/TimeManipulation")]
    public class TimeManipulationConfigs : BakuConfigs
    {
        public BoolVariable IsFrozenVar;

        public GenericDictionary<string, TimeManipulationService.ModifierPreset> presets;
    }
}