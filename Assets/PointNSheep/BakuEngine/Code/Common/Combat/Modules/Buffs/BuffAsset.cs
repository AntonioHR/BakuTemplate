using System;
using TriInspector;
using UnityEngine;
using Zenject;

namespace PointNSheep.Common.Utils
{
    public abstract class BuffAsset : ScriptableObject, IBuffPreset
    {

        public virtual BuffStackingMode StackingMode => BuffStackingMode.SingleStacking; 
        public bool hasDuration = true;
        [ShowIf(nameof(hasDuration))]
        public float duration = 5;
        [ShowIf(nameof(hasDuration))]
        public string durationModifierStat;
        public Sprite icon;

        public abstract BuffInstance GenerateInstance(BuffHolder buffHolder, DiContainer container);
        

        Sprite IBuffPreset.Icon => icon;
        float? IBuffPreset.Duration => hasDuration ? duration : null;
        string IBuffPreset.DurationModifierStatId => durationModifierStat;
    }
    public abstract class BuffAsset<TAsset, TTarget> : BuffAsset where TAsset : BuffAsset<TAsset, TTarget>
    {
        public override BuffInstance GenerateInstance(BuffHolder buffHolder, DiContainer container)
        {
            var result = BuildInstance(container);
            result.Init(buffHolder, (TAsset)this);
            return result;
        }

        protected abstract BuffInstance<TAsset, TTarget> BuildInstance(DiContainer container);
    }
    
    
}