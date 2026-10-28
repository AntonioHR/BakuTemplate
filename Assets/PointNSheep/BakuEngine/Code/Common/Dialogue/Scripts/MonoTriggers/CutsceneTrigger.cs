using System;
using System.Collections;
using System.Collections.Generic;
using PointNSheep.BakuEngine.BakuVars;
using PointNSheep.BakuEngine.Debugging;
using PointNSheep.BakuEngine.Guids;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using PointNSheep.Common.Dialogue;
using PointNSheep.Common.Utils;
using UnityEngine;
using UnityEngine.Events;
using Zenject;

namespace PointNSheep
{
    [RequireComponent(typeof(GuidObject))]
    public class CutsceneTrigger: BakuTriggerBase
    {
        public UnityEvent DialogueStarted;
        public UnityEvent DialogueFinished;
        public UnityEvent DialogueAlreadySeen;
        //Inspector Variables
        public string node;
        public bool disableIfAlreadySeen;
        [ShowIf(nameof(disableIfAlreadySeen))]
        [SerializeField] public Transform[] toDisable;
        //Private Variables
        private bool _runningChat;
        private GuidObject _guidObj;
        private State _state;
        [Inject]
        private ICutsceneRunner _cutsceneRunner;
        [Inject]
        private IObjectStateStorage _stateStorage;
        
        #region Unity Messages
        private void OnValidate()
        {
            node = node.VerifyDialogueNodeName();
        }
        protected override void Start()
        {
            PnSDebugging.DoIDAssert(_guidObj.objID, this);
            _state = _stateStorage.GetValueOrCreateDefault<State>(_guidObj.objID, new State());

            if (_state.cutsceneCompleted)
            {
                DialogueAlreadySeen.Invoke();
                // fired = true;
                if (disableIfAlreadySeen)
                {
                    gameObject.SetActive(false);
                    foreach (var item in toDisable)
                    {
                        item.gameObject.SetActive(false);
                    }
                }
            }
            base.Start();
        }
        private void OnDestroy()
        {
            Unregister();
        }
        #endregion
        #region Overrides
        protected override void OnAwake()
        {
            _guidObj = GetComponent<GuidObject>();
        }
        protected override void OnTriggered()
        {
            _cutsceneRunner.CutsceneFinished += OnCutsceneFinished;

            if (_runningChat || _cutsceneRunner.IsBusy)
                return;

            _runningChat = true;

            DialogueStarted.Invoke();
            _cutsceneRunner.StartNodeAsCutscene(node);
        }
        #endregion
        #region Helper Functions
        private void OnCutsceneFinished()
        {
            DialogueFinished.Invoke();
            Unregister();
            _state.cutsceneCompleted = true;
            _stateStorage.SetValue(_guidObj.objID, _state);
        }
        private void Unregister()
        {
            if (_runningChat && _cutsceneRunner != null)
            {
                _cutsceneRunner.CutsceneFinished -= OnCutsceneFinished;
                _runningChat = false;
            }
        } 
        #endregion
        //Data
        public struct State
        {
            public bool cutsceneCompleted;
        }
    }
}