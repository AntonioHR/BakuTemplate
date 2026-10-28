using PointNSheep.BakuEngine.Utils;
using Zenject;

namespace PointNSheep.BakuEngine.Rumble
{
    public class RumbleTrigger : BakuTriggerBase
    {
        [Inject]
        private RumbleService _rumbleService;
        public RumblePattern patternOverride;
        protected override void OnTriggered()
        {
            _rumbleService.BeginRumble(patternOverride, out var handle);
        }
    }
}