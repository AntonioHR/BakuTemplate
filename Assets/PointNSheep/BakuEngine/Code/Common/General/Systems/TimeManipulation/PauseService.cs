using System;
using PointNSheep.BakuEngine.Core;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.TimeManipulation
{
    [ProjectService]
    public class PauseService : BakuService
    {
        #region Events
        public event Action<bool> PauseStateChanged;
        #endregion
        //Private Variables
        private Count _pauseDisable;
        private Count _pauseRequest;
        private TimeManipulationService _timeManipulationService;
        //Public Properties
        public bool IsPaused { get; private set; }
        public bool HasPauseRequest => _pauseRequest.HasAny;
        public bool IsPauseEnabled => !_pauseDisable.HasAny;
        //Constructor
        public PauseService(TimeManipulationService timeManipulationService)
        {
            _timeManipulationService = timeManipulationService;
        }
        #region Public Methods
        public void AddPause()
        {
            Debug.Log("Added Pause");
            if(_pauseRequest.CountUp() && IsPauseEnabled)
            {
                Pause();
            }
        }
        public void RemovePause()
        {
            Debug.Log("Removed Pause");
            if (_pauseRequest.CountDown() && IsPaused)
            {
                UnPause();
            }
        }
        public void AddPauseDisable()
        {
            Debug.Log("Added Pause Disable");
            if(_pauseDisable.CountUp() && IsPaused)
            {
                UnPause();
            }
        }
        public void RemovePauseDisable()
        {
            Debug.Log("Removed Pause Disable");
            if(_pauseDisable.CountDown() && _pauseRequest.HasAny)
            {
                Pause();
            }
        }
        #endregion
        #region  Private Methods
        private void Pause()
        {
            Debug.Assert(!IsPaused);
            IsPaused = true;
            _timeManipulationService.AddFreeze();
            PauseStateChanged?.Invoke(true);
        }
        private void UnPause()
        {
            Debug.Assert(IsPaused);
            IsPaused = false;
            _timeManipulationService.RemoveFreeze();
            PauseStateChanged?.Invoke(false);
        }
        #endregion
    }
}