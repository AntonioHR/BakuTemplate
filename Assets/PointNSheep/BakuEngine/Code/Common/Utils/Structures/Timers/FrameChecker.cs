using UnityEngine;

namespace PointNSheep.BakuEngine.Utils
{
    public struct FrameChecker
    {
        private int _lastFrame;

        public bool HasTriggeredThisFrame => _lastFrame == Time.frameCount;

        public void OnTriggered()
        {
            _lastFrame = Time.frameCount;
        }
    }
}