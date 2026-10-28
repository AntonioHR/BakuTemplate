using System;
using FMODUnity;
using PointNSheep.BakuEngine.Combat.BulletSystem.Core;
using PointNSheep.BakuEngine.Combat.Hittables;
using UnityEngine;

namespace PointNSheep.BakuEngine.Combat.CombatStats.BulletBehaviours {
    public class SetAnimationParameterBehaviour  : IBulletBehaviour {
        public string parameterId;
        public float value;
        
        
        
        public void Register(Bullet bullet) {
            bullet.GetComponent<Animator>().SetFloat(parameterId, value);
        }
        public void DeRegister(Bullet bullet) {
        }
    }


}
