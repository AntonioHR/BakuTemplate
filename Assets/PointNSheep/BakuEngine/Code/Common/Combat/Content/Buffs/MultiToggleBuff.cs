using PointNSheep.BakuEngine.Combat.ObjectBlackboard;
using PointNSheep.BakuEngine.MultiToggles;
using PointNSheep.Common.Utils;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.Combat.Content.Buffs {
    [CreateAssetMenu(menuName = "Common/Buffs/Toggle")]
    public class MultiToggleBuff : BuffAsset<MultiToggleBuff, MultiDisabler>
    {
        public string targetId;

        protected override BuffInstance<MultiToggleBuff, MultiDisabler> BuildInstance(DiContainer container)
        {
            return new Instance();
        }
        public class Instance : BuffInstance<MultiToggleBuff, MultiDisabler>
        {
            protected override void Init()
            {
            }

            protected override void OnActivate()
            {
                target.AddDisable(Preset.targetId);
            }

            protected override void OnDeactivate()
            {
                target.RemoveDisable(Preset.targetId);
            }

        }
    }
}
