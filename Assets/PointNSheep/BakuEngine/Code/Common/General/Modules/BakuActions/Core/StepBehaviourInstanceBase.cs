using PointNSheep.BakuEngine.BakuVars;
using PointNSheep.BakuEngine.Blackboards;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.BakuActions {
    public abstract class StepBehaviourInstanceBase {
        
        protected GameObject GameObject { get; private set; }
        public BakuActionStepInstance Step { get; private set; }

        public Blackboard Blackboard => Step.Runner.Blackboard;
        public BakuActionsRunner Owner => Step.Runner;

        public void Init(BakuActionStepInstance step) {
            this.Step = step;
            this.GameObject = step.Runner.gameObject;
            Init();
        }
        public T GetCachedComponent<T>() {
            return Blackboard.GetByTypeOrComponent<T>(Step.Runner.gameObject);
        }
        public virtual float? CalculateDuration()=>null;
        public virtual float? CalculateDurationOverride()=>null;
        public virtual bool RequireContinue => false;
        public virtual bool RequireStop => false;


        protected abstract void Init();
        public virtual void Begin() { }
        public virtual void Update() { }
        public virtual void Complete() { }
        public virtual void Cancel() { }
        public virtual void Dispose()
        {
        }
    }

    public abstract class StepBehaviourInstanceBase<T> : StepBehaviourInstanceBase where T : IStepBehaviourPreset {
        protected readonly T preset;
        protected StepBehaviourInstanceBase(T preset) {
            this.preset = preset;
        }
    }
}
