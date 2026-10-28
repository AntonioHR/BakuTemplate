using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace PointNSheep.BakuEngine.Utils
{
    public class Wobble : MonoBehaviour
    {
        public Vector3 direction = new Vector3(0, 1, 0);
        public float period = 2;

        public bool useLocalMove = false;
        public float scale = 1;
        public Ease easeFunction = Ease.InOutCirc;
        public bool restartOnReenable;
        public bool nonScaledTime = false;
        private TweenerCore<Vector3, Vector3, VectorOptions> tween;

        // Start is called before the first frame update
        void Start()
        {
            if (!useLocalMove)
                tween = transform.DOMove(direction * scale, period);
            else
                tween = transform.DOLocalMove(direction * scale, period);

            tween
                .SetDelay(Random.Range(0, 1))
                .SetRelative()
                .SetEase(easeFunction)
                .SetLoops(-1, LoopType.Yoyo);
            if (nonScaledTime)
                tween.SetUpdate(UpdateType.Normal, true);
        }
        private void OnEnable()
        {
            if(tween != null && restartOnReenable)
            {
                tween.Restart();
            }
        }
        public void Stop()
        {
            DOTween.Kill(tween);
        }
    }
}