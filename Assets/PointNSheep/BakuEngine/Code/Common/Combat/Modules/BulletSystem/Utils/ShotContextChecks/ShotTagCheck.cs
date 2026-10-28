using System;
using PointNSheep.BakuEngine.Combat.BulletSystem.Core;
using PointNSheep.BakuEngine.Utils;

namespace PointNSheep.BakuEngine.Combat.BulletSystem.Utils.ShotMods
{
    [Serializable]
    public class ShotTagCheck : IConditionCheck<ShotContext>
    {
        public enum Mode
        {
            HasTag,
            DoesntHaveTag
        }

        public Mode mode;
        public string tag;

        public bool Perform(ShotContext target)
        {
            switch (mode)
            {
                case Mode.HasTag:
                    return target.tags.Contains(tag);
                case Mode.DoesntHaveTag:
                    return !target.tags.Contains(tag);
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }
}