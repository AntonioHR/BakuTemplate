using PointNSheep.BakuEngine.BakuVars;
using PointNSheep.BakuEngine.Wait;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.TimeManipulation
{
    public class TimeManipulationTrigger: MonoBehaviour
    {
        //Inspector Variables
        public float delay = 0;
        public float multiplier = .3f;
        public float realTimeDuration = .2f;
        public float falloffStart = 1;
        public FloatVariable lastUseVar;
        public float lowerResetTime = 1;
        public float lowerMultiplier = .5f;
        //Private Variables
        private bool _isRunning;
        [Inject]
        private TimeManipulationService _timeManipulationService;
        //Public Functions
        public void Fire()
        {
            if(!enabled|| !gameObject.activeInHierarchy)
                return;
            if(!_isRunning)
            {
                _isRunning = true;
                CoroutineWait.ForSecondsThenDo(delay, ()=>
                {
                    float duration = GetDuration();
                    _timeManipulationService.AddModifier(multiplier, realTimeDuration, falloffStart, Finished);
                    if(lastUseVar != null)
                        lastUseVar.Value = Time.time;
                }, this);
            }
        }

        private float GetDuration()
        {
            if (lastUseVar == null)
                return realTimeDuration;
            else if((Time.time - lastUseVar.Value) < lowerMultiplier)
            {
                return lowerMultiplier * realTimeDuration;
            } else
            {
                return realTimeDuration;
            }
        }
        private void Finished()
        {
            _isRunning = false;
        }

    }
}