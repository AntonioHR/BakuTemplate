using System;
using System.Linq;
using PointNSheep.BakuEngine.Debugging;
using PointNSheep.BakuEngine.Input;
using PointNSheep.BakuEngine.Wait;
using TriInspector;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Zenject;

namespace PointNSheep.BakuEngine.UI.Focus
{
    public class FocusTarget : MonoBehaviour
    {
        #region Actions
        public event Action<FocusChangeContextImpl> Focused;
        public event Action<FocusChangeContextImpl> Unfocused;
        #endregion
        
        #region Injected Fields
        [Inject]
        private FocusManager _focusManager;
        #endregion
        
        #region Inspector Fields
        public bool focusOnStart = true;
        public bool focusOnReenable = true;
        public bool reselectOnFocus = true;
        public bool resetFocusWhenPopped = true;
        public bool toggleInteraction = true;
        [ShowIf(nameof(toggleInteraction))]
        public CanvasGroup interactiveToggleCanvasGroup;
        public UnityEvent focusedEvent;
        public UnityEvent unfocusedEvent;
        public MonoBehaviour[] enableWhileFocused;
        public GameObject[] activateWhileFocused;
        #endregion
        
        #region public Properties
        public bool IsFocused { get; private set; }

        public bool FocusedOnThisFrame => Time.frameCount - _focusedFrame <= FrameTolerance;
        #endregion
        
        #region Constants
        private const int FrameTolerance = 1;
        #endregion
        
        #region private fields
        private bool _started;
        private GameObject _latestTarget;
        private int _focusedFrame;
        private IFocusTargetSubSelectionProvider _targetSubSelectionProvider;
        private IFocusTargetReselectFilter[] _reselectFilters;
        #endregion
        
        #region Unity Messages
        private void Awake()
        {
            _targetSubSelectionProvider = GetComponent<IFocusTargetSubSelectionProvider>();
            _reselectFilters = GetComponents<IFocusTargetReselectFilter>();
            if (toggleInteraction && interactiveToggleCanvasGroup == null)
            {
                interactiveToggleCanvasGroup = GetComponent<CanvasGroup>();
                if(interactiveToggleCanvasGroup == null)
                    interactiveToggleCanvasGroup = gameObject.AddComponent<CanvasGroup>();
            }
        }
        private void Start()
        {
            if (focusOnStart)
                RequestFocus();
            _started = true;
        }
        private void OnEnable()
        {
            if (_started && focusOnReenable)
                RequestFocus();
        }
        private void OnDisable()
        {
            if (_started)
            {
                RemoveFocus();
            }
        }

        #endregion
        
        #region Focus Switching

        public void TryFocus()
        {
            if(_focusManager.IsOnStack(this))
                return;
            RequestFocus();
        }
        public void TryRemoveFocus()
        {
            if(!IsFocused)
                return;
            RemoveFocus();
        }
        public void OnUnfocused(FocusChangeContextImpl context)
        {
            IsFocused = false;
            
            if(toggleInteraction)
                interactiveToggleCanvasGroup.interactable = false;

            try
            {
                unfocusedEvent.Invoke();
                Unfocused?.Invoke(context);
                if(EventSystem.current != null)
                    _latestTarget = EventSystem.current.currentSelectedGameObject;
                RefreshActivations();
            }
            catch (Exception e)
            {
                PnSDebugging.LogError($"Error while UI Losing focus:\n {e.Message}", gameObject);
                Debug.LogException(e);
            }
        }
        public void OnFocused(FocusChangeContextImpl context)
        {
            IsFocused = true;
            _focusedFrame = Time.frameCount;
            
            if(toggleInteraction)
                interactiveToggleCanvasGroup.interactable = true;

            try
            {
                focusedEvent.Invoke();
                Focused?.Invoke(context);
                RefreshActivations();
                bool reselectDisabled = _reselectFilters.Any(f=>f.DisableReselect);
                if (reselectOnFocus && !reselectDisabled && enabled && this != null)
                {
                    AwaitableExtensions.FireAndForget(TriggerReselect);
                }
            }
            catch (Exception e)
            {
                PnSDebugging.LogError($"Error while UI Gaining focus:\n {e.Message}", gameObject);
            }
        }
        #endregion
        
        #region public API

        public void Reselect()
        {
            GameObject target = GetFocusSelection();
            EventSystem.current.SetSelectedGameObject(target);
        }
        public void ReselectFirstTarget()
        {
            EventSystem.current.SetSelectedGameObject(null);
            CoroutineWait.OneFrameThenDo(() =>
            {
                if (this == null)
                    return;

                var sel = GetComponentInChildren<Selectable>();
                EventSystem.current.SetSelectedGameObject(sel?.gameObject);
            }, this);
        }
        public void ReselectLatestTarget()
        {
            TrySelectLastTarget();
        }
        #endregion
        
        #region Helpers
        private void RequestFocus()
        {
            _focusManager.Push(this);
        }
        private void RemoveFocus()
        {
            _focusManager.Pop(this);
            if(resetFocusWhenPopped)
            {
                _latestTarget = null;
            }
        }
        private async Awaitable TriggerReselect()
        {
            if(EventSystem.current == null)
                return;
            EventSystem.current.SetSelectedGameObject(null);
            await Awaitable.EndOfFrameAsync();
            
            if (this == null)
                return;
            
            GameObject target = GetFocusSelection();
            EventSystem.current.SetSelectedGameObject(target);
        }
        private GameObject GetFocusSelection()
        {
            //Last Target
            if (_latestTarget != null && _latestTarget.activeInHierarchy)
            {
                var parent = _latestTarget.GetComponentInParent<FocusTarget>();

                if (parent == this)
                {
                    return _latestTarget;
                }
            }
            //From Target Provider
            if (_targetSubSelectionProvider != null)
            {
                var fromTargetProvider = _targetSubSelectionProvider.GetFocusSelection();
                if (fromTargetProvider != null)
                    return fromTargetProvider;
            }
            return GetComponentInChildren<Selectable>()?.gameObject;
        }
        private bool TrySelectLastTarget()
        {
            if (_latestTarget == null)
                return false;
        
            var parent = _latestTarget.GetComponentInParent<FocusTarget>();
            if (parent != this)
                return false;
            
        
        
            CoroutineWait.OneFrameThenDo(() =>
            {
                if (this == null)
                    return;
        
                EventSystem.current.SetSelectedGameObject(_latestTarget.gameObject);
            }, this);
            return true;
        }
        private void RefreshActivations()
        {
            foreach (var item in enableWhileFocused)
            {
                item.enabled = IsFocused;
            }
            foreach (var item in activateWhileFocused)
            {
                item.SetActive(IsFocused);
            }
        }
        #endregion

    }
}