using TriInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using Zenject;

namespace PointNSheep.Common.Dialogue
{
    public class DialogueObject : MonoBehaviour
    {
        public enum ToggleMode{Self, Children, Targets}
        //Inspector Variables
        [SerializeField] private UnityEvent EventTrigger;
        [SerializeField] private string id;
        [SerializeField] private ToggleMode toggleMode = ToggleMode.Self;
        [ShowIf(nameof(toggleMode), ToggleMode.Targets)]
        [SerializeField] private GameObject[] targets;
        [SerializeField] private bool startDeactivated = false;
        //Private Variables
        private bool _registered;
        [Inject]
        private IDialogueObjectRepository _repository;

        //Properties
        public string Id { 
            get => id; 
            set
            {
                if (!_registered)
                {
                    id = value;
                    Register();
                }
                else
                {
                    Deregister();
                    id = value;
                    Register();
                }
            }
        }

        #region Unity Messages
        private void OnValidate()
        {
            id = id.Replace('-', '_');
        }
        private void Awake()
        { 
            if (enabled && !_registered)
                Register();

            OnAwake();
        }
        private void Start()
        {
            if (!_registered)
                Register();
            
            if (startDeactivated)
                gameObject.SetActive(false);
            OnStart();
        }


        #endregion
        #region Lifecycle
        private void Register()
        {
            if (id != null && id.Length > 0)
            {
                _registered = true;
                _repository.RegisterDialogueObject(this, id);
            }
        }
        private void Deregister()
        {
            if (id != null && id.Length > 0)
            {
                _registered = false;
                _repository.RemoveDialogueObject(id);
            }
        }

        #endregion
        #region public Methods
        public void Fire()
        {
            EventTrigger.Invoke();
        }
        public void Fire(Action callback)
        {
            EventTrigger?.Invoke();
            RunWithCallback(callback);
        }
        public void SetToggle(bool value)
        {
            switch (toggleMode)
            {
                case ToggleMode.Self:
                    gameObject.SetActive(value);
                    break;
                case ToggleMode.Children:
                    SetChildrenToggle(value);
                    break;
                case ToggleMode.Targets:
                    SetTargetsToggle(value);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
        #endregion
        #region Virtual Methods
        protected virtual void OnAwake()
        {
        }
        protected virtual void OnStart()
        {
        }
        protected virtual void RunWithCallback(Action callback)
        {
            callback.Invoke();
        }
        #endregion
        #region Helper Methods
        private void SetTargetsToggle(bool value)
        {
            foreach (GameObject target in targets)
            {
                target.SetActive(value);
            }
        }
        private void SetChildrenToggle(bool value)
        {
            foreach (Transform child in transform)
            {
                child.gameObject.SetActive(value);
            }
        }
        #endregion

    }
}