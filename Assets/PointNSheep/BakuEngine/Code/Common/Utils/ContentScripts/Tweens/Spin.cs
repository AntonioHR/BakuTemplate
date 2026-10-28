using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PointNSheep.BakuEngine.Utils
{
    public class Spin : MonoBehaviour
    {
        public Vector3 rotation = new Vector3(0, 0, 360);
        public float scale = 1;
        public float period = 2;

        public bool nonScaledTime = false;
        private bool restartOnReenable;
        private TweenerCore<Quaternion, Vector3, QuaternionOptions> tween;

        // Start is called before the first frame update
        void Start()
        {
            tween = transform.DOLocalRotate(rotation * scale, period, RotateMode.LocalAxisAdd).SetLoops(-1).SetEase(Ease.Linear);
            
            
            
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