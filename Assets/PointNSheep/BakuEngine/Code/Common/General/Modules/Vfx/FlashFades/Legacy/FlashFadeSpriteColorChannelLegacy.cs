using PointNSheep.Common.Utils;
using System;
using System.Linq;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using UnityEngine;
using UnityEngine.UI;

namespace PointNSheep.Tweens
{
    [DeclareFoldoutGroup("Effect")]
    [DeclareFoldoutGroup("Timing")]
    [DeclareFoldoutGroup("Targets")]
    public class FlashFadeSpriteColorChannelLegacy : MonoBehaviour
    {
        public enum Channel { R, G, B, A, Color }
        [GroupNext("Timing")]
        public float delay;
        public float interval = .5f;
        public float upTime = .2f;
        public float fadeTime = .5f;
        public float fadeBackTime = 0;
        private float period => interval + upTime + fadeTime + fadeBackTime;
        
        [GroupNext("Targets")]
        public SpriteRenderer rend;
        public SpriteRenderer[] extraRends;
        private Timer timer;
        private float stopTime = float.PositiveInfinity;
        
        [GroupNext("Effect")]
        public Channel channel;
        public float upValue = .5f;
        public float downValue = 1;

        public enum EndValue{ Up, Down, Custom }
        public EndValue endValue;
        [ShowIf(nameof(endValue), EndValue.Custom)]
        public float customEndValue;
        private float curr;

        // Start is called before the first frame update
        void Awake()
        {
            if (rend == null)
                rend = GetComponent<SpriteRenderer>();
        }
        public void SetFlashValue(float value)
        {
            SetColorLerp(value);
        }
        public void FlashFor(float seconds)
        {
            enabled = false;
            stopTime = seconds;
            enabled = true;
        }
        private void OnEnable()
        {
            timer = Timer.CreateWithCountdown(delay);
        }
        private void OnDisable()
        {
            //If was blinking temporarily, that blink is cancelled
            if (stopTime < float.PositiveInfinity)
                enabled = false;

            stopTime = float.PositiveInfinity;
            SetColorChannelValue(GetEndValue());
        }
        private float GetEndValue() {
            switch (endValue) {

                case EndValue.Up:
                    return upValue;
                case EndValue.Down:
                    return downValue;
                case EndValue.Custom:
                    return customEndValue;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private void Update()
        {
            if (timer.ElapsedSeconds < 0)
                return;

            float t = timer.ElapsedSeconds % period;
            float fadeBackStart = upTime + fadeTime + interval;

            if (t <= fadeBackStart)
                SetColorLerp(Mathf.InverseLerp(upTime, upTime + fadeTime, t));
            else
                SetColorLerp(1 - Mathf.InverseLerp(fadeBackStart, period, t));
            if (timer.ElapsedSeconds > stopTime)
            {
                enabled = false;
            }
        }

        private void SetColorLerp(float t)
        {
            this.curr = t;
            float value = Mathf.Lerp(upValue, downValue, t);
            SetColorChannelValue(value);
        }
        private void SetColorChannelValue(float value) {
            foreach (var r in extraRends.Prepend(rend)) {
                SetColorChannelValue(r, value);
            }
        }
        private void SetColorChannelValue(SpriteRenderer r, float value)
        {
            var c = r.color;

            switch (channel)
            {
                case Channel.R:
                    c.r = value;
                    break;
                case Channel.G:
                    c.g = value;
                    break;
                case Channel.B:
                    c.b = value;
                    break;
                case Channel.A:
                    c.a = value;
                    break;
                case Channel.Color:
                    c = (Color.white * value).WithAlpha(c.a);
                    break;
                default:
                    throw new NotImplementedException();
            }
            r.color = c;
        }
    }


}