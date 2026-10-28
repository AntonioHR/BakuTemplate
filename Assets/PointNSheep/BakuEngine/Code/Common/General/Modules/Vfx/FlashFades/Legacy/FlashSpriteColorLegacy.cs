using PointNSheep.Common.Utils;
using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using UnityEngine;

namespace PointNSheep.Tweens
{
    
    [DeclareFoldoutGroup("Effect")]
    [DeclareFoldoutGroup("Timing")]
    [DeclareFoldoutGroup("Targets")]
    public class FlashSpriteColorLegacy : MonoBehaviour
    {
        [GroupNext("Timing")]
        public float delay;
        public float interval = .5f;
        public float upTime = .2f;
        [GroupNext("Targets")]
        public SpriteRenderer rend;
        public List<SpriteRenderer> extraRenderers;
        [GroupNext("Effect")]
        public Color upColor = Color.white;
        public Color downColor = Color.red;

        private float Period => interval + upTime;
        private Timer _timer;
        private float _stopTime = float.PositiveInfinity;

        // Start is called before the first frame update
        void Awake()
        {
            if(rend == null)
                rend = GetComponent<SpriteRenderer>();
        }
        public void FlashFor(float seconds)
        {
            _stopTime = seconds;
            enabled = true;
        }
        private void OnEnable()
        {
            _timer = Timer.CreateWithCountdown(delay);
        }
        private void OnDisable()
        {
            _stopTime = float.PositiveInfinity;
            SetColor(false, 0);
        }

        private void Update()
        {
            if(_timer.ElapsedSeconds < 0)
                return;

            float t = _timer.ElapsedSeconds % Period;
            bool up = t < upTime;
            SetColor(up, Mathf.FloorToInt(_timer.ElapsedSeconds/Period));
            if (_timer.ElapsedSeconds > _stopTime)
            {
                enabled = false;
            }
        }

        private void SetColor(bool up, int decay)
        {
            var color = up? upColor : downColor;
            rend.color  = color;
            foreach (var r in extraRenderers)
            {
                r.color = color;
            }
        }
    }
}