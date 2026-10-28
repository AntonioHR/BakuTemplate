using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls
{
    public partial class FlockingSeeker2D
    {
        public class OscillationDash : IntervalDash
        {
            private Preset preset;

            public OscillationDash(Preset preset, FlockingSeeker2D seeker) : base(preset, seeker)
            {
                this.preset = preset;
            }
            protected override Vector2 CalculateDirection()
            {
                Vector2 dir = seeker.ToTarget.Rot90().RotatedByRandom(preset.oscillationAngleRange).normalized;
                if (Random.value > .5f)
                    dir = -dir;
                return dir;
            }



            [System.Serializable]
            public class Preset : PresetBase
            {
                public int oscillationAngleRange = 60;
                public override IntervalDash Build(FlockingSeeker2D s)
                {
                    return new OscillationDash(this, s);
                }
            }
        }
    }
}

