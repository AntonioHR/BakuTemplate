using System;
using System.Linq;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.BakuActions {
    public class BakuActionStepInstance {
        public readonly IBakuActionStepPreset preset;
        private StepBehaviourInstanceBase[] stepBehaviours;
        private Timer timer;

        public event Action Finished;
        
        public BakuActionStepInstance(IBakuActionStepPreset preset) {
            this.preset = preset;
            Build();
        }
        public BakuActionsRunner Runner { get; private set; }
        public float ElapsedSeconds => timer.ElapsedSeconds;
        public float EstimatedRemainingTime => ExpectedDuration - timer.ElapsedSeconds;

        
        
        
        #region Initialization
        private void Build() {
            stepBehaviours = preset.BuildStepBehaviourInstances().ToArray();
        }
        public void Init(BakuActionsRunner bakuActionsRunner) {
            this.Runner = bakuActionsRunner;

            foreach (var step in stepBehaviours) {
                step.Init(this);
            }
            CalculateDuration();
        }
        
        private void CalculateDuration()
        {
            ExpectedDuration = preset.MinDuration;
            
            if(stepBehaviours.Length > 0)
            {
                float durationIncrease = stepBehaviours.Max(c => c.CalculateDuration() ?? 0);
                float durationOverride = stepBehaviours.Min(c => c.CalculateDurationOverride() ?? float.PositiveInfinity);
                ExpectedDuration = Mathf.Min(Mathf.Max(preset.MinDuration, durationIncrease), durationOverride);
            }
        }
        public float ExpectedDuration { get; set; }

        #endregion
        
        public void Begin() {
            timer = Timer.CreateAndStart();
            
            foreach (var stepBehaviour in stepBehaviours) {
                stepBehaviour.Begin();
            }
        }
        public void Update() {
            foreach (var stepBehaviour in stepBehaviours) {
                stepBehaviour.Update();
            }
            CheckEnd();
        }
        private void CheckEnd() {
            
            if ((timer.ElapsedSeconds >= ExpectedDuration && stepBehaviours.All(c => !c.RequireContinue)) || 
                stepBehaviours.Any(c=>c.RequireStop))
            {
                End();
            }
        }
        public void End() {
            foreach (var stepBehaviour in stepBehaviours) {
                stepBehaviour.Complete();
            }
            Runner.OnStepFinished(this);
            Finished?.Invoke();
        }
        public void Cancel() {
            foreach (var stepBehaviour in stepBehaviours) {
                stepBehaviour.Cancel();
            }
        }

        public void Dispose()
        {
            foreach (var stepBehaviour in stepBehaviours)
            {
                stepBehaviour.Dispose();
            }
        }
    }
}
