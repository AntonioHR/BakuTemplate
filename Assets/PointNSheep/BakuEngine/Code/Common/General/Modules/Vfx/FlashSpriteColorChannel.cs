using System;
using System.Linq;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using UnityEngine;

namespace BakuEngine.Vfx
{
    public class FlashSpriteColorChannel : MonoBehaviour
    {
        public enum Channel { R, G, B, A }
        public float delay;
        public float interval = .5f;
        public float upTime = .2f;
        public bool overrideDisableValue = false;
        [ShowIf(nameof(overrideDisableValue))]
        public float disableValue = 0;
        private float period => interval + upTime;
        public SpriteRenderer rend;
        public SpriteRenderer[] extraSprites;
        private Timer timer;
        private float stopTime = float.PositiveInfinity;
        public FlashSpriteColorChannel[] higherPrioEffects = Array.Empty<FlashSpriteColorChannel>();
        public Channel channel;

        public float upValue = .5f;
        public float downValue = 1;
        private float curr;
        private int indexCalculation;
        // Start is called before the first frame update
        void Awake()
        {
            if(rend == null)
                rend = GetComponent<SpriteRenderer>();
        }
        public void FlashFor(float seconds)
        {
            enabled = false;
            stopTime = seconds;
            enabled = true;
            RefreshColor();
        }
        private void OnEnable()
        {
            timer = Timer.CreateWithCountdown(delay);
            RefreshColor();
        }
        private void OnDisable()
        {
            stopTime = float.PositiveInfinity;
            if (overrideDisableValue)
            {
                SetToOverride();
            }
            else
            {
                SetColor(false);
            }
        }

        private void SetToOverride()
        {
            SetChannelValue(rend, disableValue);

            foreach (var r in extraSprites)
            {
                SetChannelValue(r, disableValue);
            }
        }

        private void Update() {
            RefreshColor();
        }
        private void RefreshColor() {

            if(timer.ElapsedSeconds < 0)
                return;

            float t = timer.ElapsedSeconds % period;
            bool up = t < upTime;
            SetColor(up);
            if (timer.ElapsedSeconds > stopTime)
            {
                enabled = false;
            }
        }

        private void SetColor(bool up)
        {
            if (higherPrioEffects != null && higherPrioEffects.Any(e=>e.isActiveAndEnabled))
            {
                //Effect Disabled because of a higher priority effect
                return;
            }
            SetColorFor(rend, up);

            foreach (var r in extraSprites)
            {
                SetColorFor(r, up);
            }
        }

        private void SetColorFor(SpriteRenderer r, bool up)
        {

            float value = up ? upValue : downValue;
            curr = value;
            indexCalculation = (int)(value * 20) - 10;
            SetChannelValue(r, value);
        }

        private void SetChannelValue(SpriteRenderer r, float value)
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
                default:
                    throw new NotImplementedException();
            }
            r.color = c;
        }
    }


}