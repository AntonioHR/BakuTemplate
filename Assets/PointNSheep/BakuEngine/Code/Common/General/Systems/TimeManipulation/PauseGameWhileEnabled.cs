using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.TimeManipulation
{
    public class PauseGameWhileEnabled : MonoBehaviour
    {
        //Private Variables
        [Inject]
        private PauseService _pauseService;
        private void OnEnable()
        {
            _pauseService.AddPause();
        }
        private void OnDisable()
        {
            _pauseService.RemovePause();
        }
    }
}