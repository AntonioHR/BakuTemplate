using System;
using System.Collections.Generic;
using PointNSheep.BakuEngine.BakuActions;
using UnityEngine;

namespace PointNSheep.BakuEngine.Combat.BulletSystem.Core.StepBehaviours {
    public class ShootStepBehaviourNode : StepBehaviourNodeBase {

        [Range(0, 1)]
        public float fireTime;
        public ShotAsset shot;
        [NonSerialized]
        private ShootStepBehaviour behaviour;
        protected override void Init() {
            behaviour = new ShootStepBehaviour()
            {
                fireTime = fireTime,
                shotPreset = shot
            };
        }
        public override StepBehaviourInstanceBase BuildInstance() {
            return new ShootStepBehaviour.Instance(behaviour);
        }


    }

}
