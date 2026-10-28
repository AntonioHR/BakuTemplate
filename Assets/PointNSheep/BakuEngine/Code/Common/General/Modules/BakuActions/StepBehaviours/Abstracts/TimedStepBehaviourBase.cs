using UnityEngine;

namespace PointNSheep.BakuEngine.BakuActions.StepBehaviours.Abstracts {
    public abstract class TimedStepBehaviourBase : StepBehaviourInstanceBase{
        protected bool Fired { get; private set; }

        protected abstract float NormalizedFireTimeBase { get; }
        protected abstract bool ForceFire { get; }
        public virtual float FireTimeOffset => 0;

        protected float FireTimeAbsolute => Mathf.Max(FireTimeOffset + (Step.ExpectedDuration * NormalizedFireTimeBase), 0);

        public override void Begin()
        {
            if (FireTimeAbsolute == 0)
                Fire();
        }
        public override void Update()
        {
            if (Step.ElapsedSeconds >= FireTimeAbsolute && !Fired)
            {
                Fire();
            }

            OnUpdate();
        }

        protected virtual void OnUpdate()
        {
        }

        public override void Complete()
        {
            if (!Fired && ForceFire)
                Fire();
        }

        private void Fire()
        {
            Fired = true;
            OnFired();
        }

        protected abstract void OnFired();
    }
}
