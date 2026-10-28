using System;
using PointNSheep.BakuEngine.IdTriggers;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.ObjectInspection
{

    public abstract class Inspectable : MonoBehaviour
    {
        [SerializeReference]
        public ContextCallbackTrigger completionAction;

        public bool disableOnComplete;

        [SerializeReference]
        public ITrigger inspectEndAction;

        public Transform inspectOverride;

        [SerializeReference, SerializeField]
        private IBehaviour<Inspectable>[] behaviours;

        private IdTriggerContext _triggerContext;
        private bool _disabled;
        public event Action OnTargeted;
        public event Action OnNotTargeted;
        public event Action InspectStarted;
        public event Action InspectFinished;
        public bool CanBeInspected => !_disabled;
        public Vector3 InspectPosition => inspectOverride != null ? inspectOverride.position : transform.position;
        public bool IsBeingInspected => Inspector != null;
        public bool IsBeingTargeted { get; private set; }
        public ObjectInspector Inspector { get; private set; }

        
        #region Unity Messages
        private void Awake() {
            _triggerContext = GetComponent<IdTriggerContext>();
            behaviours.InitBehaviours(this);
        }
        #endregion
        #region Public Methods
        public async Awaitable Inspect(ObjectInspector objectInspector, Action finished)
        {
            this.Inspector = objectInspector;
            InspectStarted?.Invoke();
            _triggerContext?.FireTrigger("inspect-start");
            var completed = await RunInspect();
            Inspector = null;
            _triggerContext?.FireTrigger("inspect-finished");
            InspectFinished?.Invoke();
            finished?.Invoke();
            inspectEndAction?.Fire();

            if (completed)
            {
                _disabled = true;
                var completionAwaitable = RunOnComplete();
                if (completionAwaitable != null)
                    await completionAwaitable;
                AfterComplete();
            }
        }        public void OnNotTargetedBy(ObjectInspector objectInspector)
        {
            IsBeingTargeted = false;
            OnNotTargeted?.Invoke();
        }
        public void OnTargetedBy(ObjectInspector objectInspector)
        {
            IsBeingTargeted = true;
            OnTargeted?.Invoke();
        }
        #endregion
        #region Virtual and Abstract Methods
        protected abstract void OnAwake();
        protected abstract Awaitable<bool> RunInspect();
        protected virtual Awaitable RunOnComplete()
        {
            return null;
        }
        #endregion
        #region Helpers
        private void AfterComplete()
        {
            if (disableOnComplete) {
                gameObject.SetActive(false);
            }
        }
        #endregion
        
    }
}