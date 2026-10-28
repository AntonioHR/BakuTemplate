using PointNSheep.BakuEngine.UI.Focus;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;

namespace PointNSheep.BakuEngine.UI.SelectionEffects
{
    public abstract class SelectionEffect : MonoBehaviour, ISelectHandler, IDeselectHandler
    {
        public enum Mode { EventSystem, Manual, Enable }
        public Mode mode;
        [FormerlySerializedAs("ignoreFirst")] public bool ignoreFirstSelect ;
        public bool ignoreUpOnFocusFrame = false;


        // bool didFirst;
        private bool started;

        private bool? state = null;
        private int enableFrameIndex;
        private FocusTarget focusParent;

        private void Awake()
        {
            OnAwake();
        }

        private void Start()
        {
            started = true;
            if (ignoreUpOnFocusFrame)
                focusParent = GetComponentInParent<FocusTarget>();
            
            if(mode == Mode.EventSystem)
                Apply(EventSystem.current.currentSelectedGameObject == gameObject);
            else if (mode == Mode.Enable)
            {
                OnApply(true);
            }
            else if(state == null)
                OnApply(false);

            OnStart();
        }

        protected virtual void OnStart()
        {
        }

        private void OnEnable()
        {
            enableFrameIndex = Time.frameCount;
            if(!started)
                return;
            
            if(mode == Mode.EventSystem)
                OnApply(EventSystem.current.currentSelectedGameObject == gameObject);
            if(mode ==  Mode.Enable)
                OnApply(true);
            AfterOnEnable();
        }

        protected virtual void AfterOnEnable()
        {
        }

        private void OnDisable()
        {
            if(!started)
                return;
            
            if(mode == Mode.EventSystem)
                OnApply(false);
        }

        public bool IsSelected()
        {
            Debug.Assert(mode == Mode.Manual, gameObject);
            return (state.HasValue && state.Value);
        }
        
        public void SetSelected(bool selected)
        {
            Debug.Assert(mode == Mode.Manual, gameObject);
            Apply(selected);
        }

        private void Apply(bool value)
        {
            if (value == state)
                return;
            
            if(value == true && ignoreUpOnFocusFrame && FocusOnThisFrameCheck())
                return;
            
            if(ignoreFirstSelect && !state.HasValue && value == true)
            {
                state = true;
                return;
            }
            
            
            state = value;
            OnApply(value);
        }

        private bool FocusOnThisFrameCheck()
        {
            if (focusParent != null && (focusParent.FocusedOnThisFrame || !focusParent.IsFocused))
                return true;
            if (Time.frameCount - enableFrameIndex <= FrameTolerance)
                return true;
            return false;
        }
        private const int FrameTolerance = 1;

        protected abstract void OnApply(bool selected);
        protected virtual void OnAwake()
        {
        }

        
        void ISelectHandler.OnSelect(BaseEventData eventData)
        {
            if (mode == Mode.EventSystem)
                OnApply(true);
        }
        void IDeselectHandler.OnDeselect(BaseEventData eventData)
        {
            if (mode == Mode.EventSystem)
                OnApply(false);
        }
    }
}