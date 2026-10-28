using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls
{
    public partial class FlockingSeeker2D
    {
        public abstract class IntervalDash
        {

            //State
            Timer timer;
            private Vector2 direction;
            private bool moving;
            //Dependencies
            protected FlockingSeeker2D seeker;
            private PresetBase _preset;

            protected IntervalDash(PresetBase preset, FlockingSeeker2D seeker)
            {
                this._preset = preset;
                this.seeker = seeker;
            }

            public virtual bool ShouldMove => true;

            public Vector2 UpdateVelocity()
            {
                if (timer.CountdownOver || timer.Stopped)
                {
                    if (moving)
                        return GetMovementVelocity();
                    else if (ShouldMove)
                    {
                        moving = true;
                        direction = CalculateDirection();
                        timer.Restart();
                    }
                    else
                    {
                        timer.ClearAndStop();
                    }
                }

                return Vector2.zero;
            }
            private Vector2 GetMovementVelocity()
            {
                float t = timer.ElapsedSeconds / _preset.duration;
                float speed = (_preset.speedCurve.Evaluate(t) * _preset.speed);

                //seeker._navMeshAgent.Move(direction * speed * Time.deltaTime);


                if (timer.ElapsedSeconds > _preset.duration)
                    Reset();

                return  direction * speed;
            }

            public void Reset()
            {
                timer = Timer.CreateWithCountdown(Mathf.Lerp(_preset.intervalMin, _preset.intervalMax, Random.value));
                moving = false;
            }
            protected abstract Vector2 CalculateDirection();


            [System.Serializable]
            public abstract class PresetBase
            {
                public float intervalMin = 1;
                public float intervalMax = 2;

                public float duration => distance / speed;
                public float speed = 5;
                public float distance = 1;

                public AnimationCurve speedCurve = AnimationCurve.Constant(0, 1, 1);

                public abstract IntervalDash Build(FlockingSeeker2D s);
            }
        }
    }

}

