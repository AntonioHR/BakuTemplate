using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls
{
    public partial class FlockingSeeker2D
    {
        public class PositioningDash : IntervalDash
        {
            private Preset preset;

            public PositioningDash(Preset preset, FlockingSeeker2D seeker) : base(preset, seeker)
            {
                this.preset = preset;
            }
            protected override Vector2 CalculateDirection()
            {
                float rangeT = CalculateRangeDirection();

                if(rangeT != 0)
                {
                    //If needs to get closer or farther
                    return seeker.ToTarget.RotatedByRandom(preset.dashAngleRange).normalized * rangeT;
                } 


                    //If is in correct range we can move to the intended angle

                float angle = Vector2.SignedAngle(seeker.FromTarget, Vector2.right) % 90;
                if(Mathf.Abs(angle) > preset.targetAngleMax)
                {
                    float tan = Mathf.Tan(angle);

                    Vector2 tanVec = seeker.FromTarget.Rot90().normalized;
                    if (tan < 0)
                        tanVec = -tanVec;

                    return tanVec.RotatedByRandom(preset.dashAngleRange);
                }

                return Random.insideUnitCircle;
            }

            private float CalculateRangeDirection()
            {
                float range = seeker.ToTarget.magnitude;
                if (range < preset.targetRangeMin)
                {
                    return -1;
                }
                else if (range > preset.targetRangeMax)
                {
                    return 1;
                }
                else
                {
                    return 0;
                }
            }



            [System.Serializable]
            public class Preset : PresetBase
            {
                public float targetRangeMin = 2;
                public float targetRangeMax = 4;

                public float dashAngleRange = 15;

                [Range(15, 90)]
                public float targetAngleMax = 45;

                public override IntervalDash Build(FlockingSeeker2D s)
                {
                    return new PositioningDash(this, s);
                }
            }
        }
    }
}

