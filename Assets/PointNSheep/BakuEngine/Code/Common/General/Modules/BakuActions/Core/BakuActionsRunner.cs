using System;
using System.Linq;
using PointNSheep.BakuEngine.BakuVars;
using PointNSheep.BakuEngine.Blackboards;
using PointNSheep.BakuEngine.Combat.ObjectBlackboard;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.BakuActions {
    [RequireComponent(typeof(BlackboardComponent))]
    public class BakuActionsRunner : MonoBehaviour {
        public Blackboard Blackboard => BlackboardComponent.Blackboard;
        
        public BlackboardComponent BlackboardComponent { get; private set; }

        public event Action ActionFinished;
        private Action<bool> _stoppedCallback;
        private Observable<BakuActionStepInstance> _currentStep;
        public IBakuActionPreset CurrentAction { get; private set; }
        public BakuActionStepInstance CurrentActionStep => _currentStep.Value;
        public bool HasAnAction => !Equals(CurrentAction, null);

        #region Event Functions

        private void Awake() {
            BlackboardComponent = GetComponent<BlackboardComponent>();
            _currentStep.AddListener(OnStepChanged);
        }

        private void Update() {
            if (CurrentActionStep != null) {
                CurrentActionStep.Update();
            }
        }

        #endregion
        public void Run(IBakuActionPreset graph, Action<bool> stoppedCallback) {
            
            Debug.Assert(CurrentActionStep == null);
            CurrentAction = graph;
            this._stoppedCallback = stoppedCallback;

            var options = graph.GetStepOptions();

            var preset = options.SelectByScore(this);
            _currentStep.Value = preset.BuildInstanceFor(this);
            Debug.Assert(CurrentActionStep != null, nameof(CurrentActionStep) + " != null");
            CurrentActionStep.Init(this);
            CurrentActionStep.Begin();
        }
        public void OnStepFinished(BakuActionStepInstance stepInstance) {
            Debug.Assert(stepInstance == CurrentActionStep);

            IBakuActionStepPreset[] nextOptions = CurrentAction.GetNextOptions(stepInstance.preset);
            if (nextOptions != null && nextOptions.Any()) {
                var next = nextOptions.SelectByScore(this);
                _currentStep.Value = next.BuildInstanceFor(this);
                CurrentActionStep.Init(this);
                CurrentActionStep.Begin();
            } else {
                OnActionFinished();
            }
        }
        private void OnActionFinished() {
            OnFinished(true);
        }
        public void Cancel() {
            if (CurrentAction != null) {
                CurrentActionStep.Cancel();
                OnFinished(false);
            }
        }
        private void OnFinished(bool b) {

            CurrentAction = null;
            _currentStep.Value = null;
            var temp = _stoppedCallback;
            _stoppedCallback = null;
            temp?.Invoke(b);
            ActionFinished?.Invoke();
        }
        

        private void OnStepChanged(BakuActionStepInstance previousValue, BakuActionStepInstance newValue)
        {
            if (previousValue != null)
            {
                previousValue.Dispose();
            }
        }
    }

}
