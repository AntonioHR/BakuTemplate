using System;
using PointNSheep.BakuEngine.Wait;
using TriInspector;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace PointNSheep.BakuEngine.Utils
{
    [DeclareFoldoutGroup("Baku Trigger")]
    public abstract class BakuTriggerBase : MonoBehaviour
    {
        //Nested Types
        public enum Target
        {
            Nothing,
            Button,
            ColliderTag,
            TriggerProvider
        }
        //Inspector Variables

        [GroupNext("Baku Trigger")]
        [SerializeField] private bool repeatable = true;
        
        [FormerlySerializedAs("delay"),SerializeField] private float triggerDelay = 0;

        [SerializeField] private bool fireOnStart;

        [SerializeField] private Target AutoTriggerBy;

        [SerializeField, TagField, ShowIf(nameof(IsColliderTag))]  
        private string targetTag;

        [SerializeField, ShowIf(nameof(IsColliderTag))]
        public bool fireOnStay;
        [SerializeField, ShowIf(nameof(fireOnStay))]
        public float touchRepeatDelay = 1.5f;
        [UnGroupNext]
        protected bool fired;
        private bool subscribed;
        private ITriggerProvider triggerProvider;
        private readonly Timer _repeatTouchTimer = Timer.CreateWithInfiniteElapsed();

        #region Private Properties

        private bool IsColliderTag => AutoTriggerBy == Target.ColliderTag;

        #endregion


        //Unity Messages
        private void Awake()
        {
            SubscribeToAutoTrigger();
            OnAwake();
        }

        protected virtual void Start()
        {
            // PnSDebugging.Assert(subscribed, "Mono Trigger didn't fire Awake. Did you hide the Awake Message in a subclass", this);
            if (fireOnStart)
                Fire();
        }

        private void OnDestroy()
        {
            if (subscribed)
                UnsubscribeToAutoTrigger();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            CheckTouch(other);
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            if(fireOnStay)
                CheckTouch(other);
        }

        private void CheckTouch(Collider2D other)
        {
            if (AutoTriggerBy == Target.ColliderTag && !_repeatTouchTimer.HasCountdown && other.CompareTag(targetTag))
            {
                _repeatTouchTimer.StartCountdown(touchRepeatDelay);
                Fire();
            }
        }

        //Public Properties
        //Abstract Functions
        protected abstract void OnTriggered();

        [Button, HideInEditMode]
        //Public Functions
        public void Fire()
        {
            if (!repeatable && fired)
                return;
            fired = true;
            
            if(triggerDelay <= 0)
                OnTriggered();
            else
                CoroutineWait.ForSecondsThenDo(triggerDelay, OnTriggered, this);
        }

        protected virtual void OnAwake()
        {
        }

        #region Private Functions

        private void SubscribeToAutoTrigger()
        {
            subscribed = true;
            switch (AutoTriggerBy)
            {
                case Target.Nothing:
                    break;
                case Target.Button:
                    var bttn = GetComponentInParent<Button>();
                    bttn.onClick.AddListener(Fire);
                    break;
                case Target.TriggerProvider:
                    triggerProvider = GetComponentInParent<ITriggerProvider>();
                    Debug.Assert(triggerProvider != null, gameObject);
                    triggerProvider.Trigger.AddListener(Fire);
                    break;
            }
        }

        private void UnsubscribeToAutoTrigger()
        {
            switch (AutoTriggerBy)
            {
                case Target.Nothing:
                    break;
                case Target.Button:
                    var bttn = GetComponent<Button>();
                    if (bttn != null)
                        bttn.onClick.RemoveListener(Fire);
                    break;
                case Target.TriggerProvider:
                    triggerProvider.Trigger.RemoveListener(Fire);
                    break;
            }
        }

        #endregion

        #region Private Variables

        #endregion
    }
}