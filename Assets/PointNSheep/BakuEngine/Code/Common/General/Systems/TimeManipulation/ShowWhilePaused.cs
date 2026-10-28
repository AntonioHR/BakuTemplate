using UnityEngine;
using UnityEngine.Events;
using Zenject;

namespace PointNSheep.BakuEngine.TimeManipulation
{
    public class ShowWhilePaused: MonoBehaviour
    {

        //Public Properties
        public UnityEvent onPause;
        public UnityEvent onUnpause;
        //Private Variables
        [Inject]
        private PauseService _pauseService;
        

        //Public Functions
        public void Start()
        {
            _pauseService.PauseStateChanged += PauseToggle;
            PauseToggle(_pauseService.IsPaused);
        }
        private void OnDestroy()
        {
            _pauseService.PauseStateChanged -= PauseToggle;
        }
        public void PauseToggle(bool value)
        {
            gameObject.SetActive(value);
            if(value)
                onPause?.Invoke();
            else
                onUnpause?.Invoke();
        }

    }
}