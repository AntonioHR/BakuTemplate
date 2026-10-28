using OdinSerializer.Utilities;
using PointNSheep.BakuEngine.UI;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using UnityEngine;
using UnityEngine.Events;
using Zenject;

namespace PointNSheep.BakuEngine.TimeManipulation
{
    //This could probably be transformed to not be a MonoBehaviour 
    [DeclareFoldoutGroup("Events")]
    public abstract class ScenePauserBase : MonoBehaviour
    {
        //Constants
        private const float SafetyDelay = .1f;
        //Inspector Fields
        [SerializeReference] public IToggle[] toggles;
        [Group("Events")]
        public UnityEvent onPause, onUnpause;
        //Private Variables
        [Inject]
        private PauseService _pauseService;
        [Inject]
        private PopupSpawnService _popupSpawnService;
        [Inject]
        private DiContainer _container;
        private PopupView _popupView;
        private bool _pauseUp;
        private Timer _safetyTimer;
        //Properties
        public bool IsPaused => _pauseService.IsPaused;
        //Abstract Methods
        protected abstract void StopListening();
        protected abstract void StartListening();
        #region Lifecycle Methods
        private void Start()
        {
            StartListening();
        }
        protected void OnAwake()
        {
        }
        private void OnEnable()
        {
            _safetyTimer = Timer.CreateWithCountdown(SafetyDelay);
        }
        private void OnDestroy()
        {
            if (_pauseService != null && _pauseService.IsPaused)
            {
                Unpause();
            }
            StopListening();
        }
        #endregion
        #region Helper Methods
        protected void Toggle<T>() where T : PopupView
        {
            if (!_pauseService.HasPauseRequest)
            {
                TriggerPause<T>();
            }
            else
            {
                TriggerUnpause<T>();
            }
        }
        protected void TriggerUnpause<T>() where T : PopupView
        {
            if (!isActiveAndEnabled)
                return;
            if (!_safetyTimer.CountdownOver)
                return;
            if (!_pauseService.HasPauseRequest)
            {
                Debug.LogWarning("Triggering Unpause without pause. Ignored");
                return;
            }
            if (_popupView != null && _popupView is T)
                _popupView.Close();
        }
        protected void TriggerPause<T>() where T: PopupView
        {
            if (!isActiveAndEnabled)
                return;
            if (!_safetyTimer.CountdownOver)
                return;
            if (_pauseService.HasPauseRequest)
            {
                Debug.LogWarning("Triggering Pause When Already Paused. Ignored");
                return;
            }
            
            
            Pause<T>();
        }
        private void Pause<T>() where T : PopupView
        {
            if (_pauseUp)
                return;

            _pauseUp = true;
            Debug.Assert(!_pauseService.IsPaused);
            _pauseService.AddPause();
            onPause.Invoke();
            toggles.ForEach(t => t.SetOn(true));
            Debug.Assert(_pauseService.IsPaused);

            _popupView = _popupSpawnService.SpawnSimplePopupView<T>(_container);

            _popupView.Destroyed += Unpause;
        }
        private void Unpause()
        {
            if (!_pauseUp)
                return;

            _pauseUp = false;
            Debug.Assert(_pauseService.HasPauseRequest);
            _pauseService.RemovePause();
            toggles.ForEach(t => t.SetOn(false));
            onUnpause.Invoke();
            Debug.Assert(!_pauseService.HasPauseRequest);
        }
        #endregion
    }
}