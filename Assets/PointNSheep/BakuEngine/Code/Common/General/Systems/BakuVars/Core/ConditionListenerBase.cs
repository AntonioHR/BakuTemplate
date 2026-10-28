using System;
using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.BakuVars;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.BakuVars
{
    public abstract class ConditionListenerBase : MonoBehaviour
    {
        public enum ConditionBehaviour {
            None,
            Down,
            Up
        }

        [Inject]
        private BakuVarsStorageService _varsStorage;
        [SerializeReference]
        public GraphConditionNode graph;
        public ConditionBehaviour onDestroyBehaviour;
        private BakuVar[] _targetVariables;
        private Observable<bool> _isUp;


        #region Unity Messages


        private void Start() {
            _targetVariables = GetVariables();
            foreach (var variable in _targetVariables)
            {
                _varsStorage.AddListener(variable, OnVarChange);
            }

            _isUp = new Observable<bool>(Check(), OnIsUpChanged);
            OnStart();

            if (_isUp.Value)
                OnIsUp(isFirstTime: true);
            else
                OnIsDown(isFirstTime: true);
        }
        protected virtual void OnStart()
        {
        }

        private void OnDestroy()
        {
            if (_targetVariables == null)
                return;
            foreach (var variable in _targetVariables)
            {
                _varsStorage.RemoveListener(variable, OnVarChange);
            }
            
            FireBehaviour(onDestroyBehaviour);
            Cleanup();
        }
        protected virtual void Cleanup() { }

        #endregion

        protected abstract void OnIsUp(bool isFirstTime = false);
        protected abstract void OnIsDown(bool isFirstTime = false);
        
        private void OnVarChange(object obj)
        {
            _isUp.Value = Check();
        }

        private bool Check() {
            return graph.Evaluate();
        }
        private void OnIsUpChanged(bool _, bool isUp)
        {
            if (isUp)
            {
                OnIsUp();
            }
            else
            {
                OnIsDown();
            }
        }

        public void ForceRetrigger()
        {
            if(_isUp.Value)
                OnIsUp();
            else
            {
                OnIsDown();
            }
        }

        private BakuVar[] GetVariables()
        {
            IEnumerable<BakuVar> rawVarSet = graph.GetVars();

            return rawVarSet.Distinct().Where(v => v != null).ToArray();
        }

        private void FireBehaviour(ConditionBehaviour behaviour) {

            switch (behaviour) {

                case ConditionBehaviour.None:
                    break;
                case ConditionBehaviour.Down:
                    _isUp.Value = false;
                    break;
                case ConditionBehaviour.Up:
                    _isUp.Value = true;
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }

}