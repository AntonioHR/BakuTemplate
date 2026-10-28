using UnityEngine;
using Zenject;

namespace PointNSheep.Common.Utils {
    public interface IBuffPreset {
        Sprite Icon { get; }
        float? Duration { get; }
        string DurationModifierStatId { get; }
        BuffStackingMode StackingMode { get; }
        BuffInstance GenerateInstance(BuffHolder buffHolder, DiContainer container);
    }
}
