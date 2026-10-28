using PointNSheep.BakuEngine.Combat.BulletSystem.Core;
using TriInspector;
using UnityEngine;

namespace PointNSheep.BakuEngine.Combat.BulletSystem.ButtonShooter {
    [CreateAssetMenu(menuName = "BakuEngine/Combat/ ButtonShoot Preset")]
    public class ButtonShootWeapon : ScriptableObject {
        
        [Header("Shot Parameters")]
        public float fireKnockback = 10;
        public float fireRate = 2;
        public int clipCapacity = 6;
        public float reloadTime = 1;
        public string displayName;

        [ShowInInspector]
        public float DpsEstimate => attack.DamageEstimate / (ShotInterval + ShotDuration);

        [ShowInInspector]
        public float EpsEstimate => attack.EffectivenessEstimate / (ShotInterval + ShotDuration);
        
        [Indent]
        [Title("Attack")]
        [InlineProperty]
        [HideLabel]
        public BulletAttackBlueprint attack;


        private float ShotDuration => (attack.shootTimes - 1) * attack.shotInterval;
        [ShowInInspector]
        private float ShotInterval => 1 / fireRate;
        
        [ShowInInspector]
        public float DpClipEstimate => attack.DamageEstimate * clipCapacity;
        [ShowInInspector]
        public float EpClipEstimate => attack.EffectivenessEstimate * clipCapacity;

        [ShowInInspector]
        public float ClipDuration => (((attack.shootTimes - 1) * attack.shotInterval) * clipCapacity) + clipCapacity / fireRate;
    }

}
