using UnityEngine.Events;

namespace PointNSheep.BakuEngine.Utils
{
    public interface ITriggerProvider
    {
        public UnityEvent Trigger { get; }
    }
}