using System;
using PointNSheep.BakuEngine.BakuActions.StepBehaviours;
using PointNSheep.BakuEngine.CharacterControls.Core;
using PointNSheep.BakuEngine.IdTriggers;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls {
    public class PhysicsDashState : DashStateBase {
        private Timer _dashTimer;
        private readonly bool _exitWithNoSpeed;

        public PhysicsDashState(Vector2 direction, float? speedOverride, float distance, Action callback, bool exitWithNoSpeed = true, LookBehaviour lookBehaviour = LookBehaviour.LookForward) 
            : base(direction, speedOverride, distance, callback, lookBehaviour)
        {
            _exitWithNoSpeed =  exitWithNoSpeed;
        }
        protected override void Begin() {
            base.Begin();
            Mover.rb.linearVelocity = Speed * Direction;
            _dashTimer = Timer.CreateAndStart(Timer.TimeMode.Fixed);
        }

        public override void FixedUpdate() {
            Mover.rb.linearVelocity = Speed * Direction;
            if(_dashTimer.ElapsedSeconds > Duration)
                ExitToFree();
        }

        protected override void Stop()
        {
            if(_exitWithNoSpeed)
                Mover.rb.linearVelocity = Vector2.zero;
        }
    }
}
