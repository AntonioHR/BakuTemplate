using PointNSheep.BakuEngine.Blackboards;
using PointNSheep.BakuEngine.Combat.ObjectBlackboard;
using UnityEngine;
using Zenject;

namespace PointNSheep.Common.Utils
{
    [CreateAssetMenu(menuName = "Common/Buffs/Stats")]
    public class StatBuffAsset : BuffAsset<StatBuffAsset, BlackboardComponent>
    {
        public string statId;
        [SerializeReference]
        public StatMod modifier;

        public override BuffStackingMode StackingMode => BuffStackingMode.MultipleInstances;

        protected override BuffInstance<StatBuffAsset, BlackboardComponent> BuildInstance(DiContainer container)
        {
            return new Instance();
        }
        public class Instance : BuffInstance<StatBuffAsset, BlackboardComponent>
        {
            private StatVariable stat;
            protected override void Init()
            {
                stat = target.Get<StatVariable>(Preset.statId);
            }

            protected override void OnActivate()
            {
                var mod = Preset.modifier;
                    
                stat.AddModifier(mod);
            }

            protected override void OnDeactivate()
            {
                stat.RemoveModifier(Preset.modifier);
            }

        }
    }
}