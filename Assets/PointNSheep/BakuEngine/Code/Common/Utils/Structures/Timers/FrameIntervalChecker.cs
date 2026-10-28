using UnityEngine;

namespace PointNSheep.BakuEngine.Utils
{
    public struct FrameIntervalChecker
    {
        private int _nextFrame;

        public readonly int FrameIntervalBase;
        public readonly int FrameIntervalBonusRange;

        public FrameIntervalChecker(int frameIntervalBase, int frameIntervalBonusRange)
        {
            FrameIntervalBase = frameIntervalBase;
            FrameIntervalBonusRange = frameIntervalBonusRange;
            _nextFrame = 0;
        }

        public bool Available => Time.frameCount >= _nextFrame;

        public void OnTriggered()
        {
            _nextFrame = Time.frameCount + FrameIntervalBase + UnityEngine.Random.Range(0, FrameIntervalBonusRange + 1);
        }
    }


}