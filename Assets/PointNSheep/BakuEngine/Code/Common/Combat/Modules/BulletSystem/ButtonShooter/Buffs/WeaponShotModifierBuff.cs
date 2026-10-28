using PointNSheep.BakuEngine.Combat.BulletSystem.Core;
using PointNSheep.BakuEngine.Combat.BulletSystem.Utils.ShotMods;
using PointNSheep.Common.Utils;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.Combat.BulletSystem.ButtonShooter.Buffs {
    
    [CreateAssetMenu(menuName = "BakuEngine/Combat/Buffs/Weapon Shot Modifier Buff")]
    public class WeaponShotModifierBuff : BuffAsset<WeaponShotModifierBuff, ButtonShooterStatus> {
        [SerializeReference]
        public IShotModifier[] shotMods;

        protected override BuffInstance<WeaponShotModifierBuff, ButtonShooterStatus> BuildInstance(DiContainer container) {
            return new Instance();
        }
        public class Instance : BuffInstance<WeaponShotModifierBuff, ButtonShooterStatus> {
            protected override void OnDeactivate() {
                foreach (var mod in Preset.shotMods) {
                    target.RemoveShotMod(mod);
                }
            }
            protected override void OnActivate() {
                foreach (var mod in Preset.shotMods) {
                    target.AddShotMod(mod);
                }
            }
            protected override void Init() {
            }
        }

    }
}
