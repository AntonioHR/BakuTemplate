using System;
using PointNSheep.BakuEngine.Combat.BulletSystem.Core;
using TriInspector;
using UnityEngine;

namespace PointNSheep.BakuEngine.Combat.BulletSystem.Utils.ShotMods {
    [Serializable]
    public class PiercingShotMod : IShotModifier {

        public void BeforePrepare(ShotContext context) {
        }
        public void AfterPrepare(ShotContext context) {
            for (int index = 0; index < context.pattern.Length; index++) {
                context.pattern[index].stats.piercing = true;
            }
        }
    }
    
    [Serializable]
    public class AOEShotMod : IShotModifier {
        public float aoeSize = 1;
        public bool overrideShot = false;
        [ShowIf(nameof(overrideShot))]
        [SerializeReference]
        public IShot aoeShotOverride;
        public void BeforePrepare(ShotContext context) {
        }
        public void AfterPrepare(ShotContext context) {
            for (int index = 0; index < context.pattern.Length; index++) {
                context.pattern[index].stats.aoeEnabled = true;
                if (overrideShot) {
                    context.pattern[index].stats.aoeShotOverride = aoeShotOverride;
                }
                
                context.pattern[index].stats.aoeSize = aoeSize;
            }
        }
    }
}
