using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Debug = System.Diagnostics.Debug;

namespace PointNSheep.BakuEngine.Utils
{
    public class RectTransformWobble : MonoBehaviour
    {
        public Vector2 direction = new Vector3(0, 1);
        public float period = 2;

        public float scale = 1;
        public Ease easeFunction = Ease.InOutCirc;
        public bool centerOnStartPosition = false;
        public bool restartOnReenable;
        public bool nonScaledTime = false;
        private Tween _tween;
        private RectTransform _rectTransform;

        // Start is called before the first frame update
        void Start()
        {
            _rectTransform = transform as RectTransform;
            Debug.Assert(_rectTransform != null, nameof(_rectTransform) + " != null");
            
            if (centerOnStartPosition)
            {
                _rectTransform.anchoredPosition -= direction * scale * .5f;
            }

            _tween = _rectTransform.DOAnchorPos(direction * scale, period);

            _tween
                .SetDelay(Random.Range(0, 1))
                .SetRelative()
                .SetEase(easeFunction)
                .SetLoops(-1, LoopType.Yoyo);
            if (nonScaledTime)
                _tween.SetUpdate(UpdateType.Normal, true);
        }
        private void OnEnable()
        {
            if(_tween != null && restartOnReenable)
            {
                _tween.Restart();
            }
        }
        public void Stop()
        {
            DOTween.Kill(_tween);
        }
    }
}