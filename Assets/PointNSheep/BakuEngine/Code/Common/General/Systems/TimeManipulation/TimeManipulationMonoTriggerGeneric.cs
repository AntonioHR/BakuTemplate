using PointNSheep.BakuEngine.Utils;
using PointNSheep.BakuEngine.Wait;
using Zenject;

namespace PointNSheep.BakuEngine.TimeManipulation
{
    public class TimeManipulationMonoTriggerGeneric : BakuTriggerGeneric
    {
        //Inspector Variables
        public float delay = 0;
        public float multiplier = .3f;
        public float realTimeDuration = .2f;
        public float falloffStart = 1;
        //private Properties
        private bool _isRunning;
        [Inject]
        private TimeManipulationService _timeManipulationService;
        protected override void OnTriggered()
        {
            if (!enabled || !gameObject.activeInHierarchy)
                return;
            if (!_isRunning)
            {
                _isRunning = true;
                if(delay > 0)
                    CoroutineWait.ForSecondsThenDo(delay, AddModifier, this);
                else
                {
                    AddModifier();
                }
            }
        }

        private void AddModifier()
        {
            _timeManipulationService.AddModifier(multiplier, realTimeDuration, falloffStart, Finished);
        }

        private void Finished()
        {
            _isRunning = false;
        }
    }
}