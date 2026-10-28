using System;
using System.Collections.Generic;
using System.Linq;
using TriInspector;
using UnityEngine;

namespace PointNSheep.BakuEngine.Combat.BulletSystem.Core {
    
    [Serializable]
    public class BulletAttackBlueprint  {
        
        public int shootTimes = 1;
        public float shotInterval = .2f;
        [Indent]
        [Title("Shot")]
        [InlineProperty]
        [HideLabel]
        [SerializeReference]
        public IShot shot;
        
        public IEnumerable<IShot> BuildSequence() {
            return Enumerable.Repeat(shot, shootTimes);
        }

        [ShowInInspector]
        public float EffectivenessEstimate => shootTimes * shot.EffectivenessEstimateSum;
        
        [ShowInInspector]
        public float DamageEstimate => shootTimes * shot.DamageEstimate;
    }
}
