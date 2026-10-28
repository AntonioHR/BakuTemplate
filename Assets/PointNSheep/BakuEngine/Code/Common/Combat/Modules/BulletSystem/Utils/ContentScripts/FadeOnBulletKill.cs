using System;
using DG.Tweening;
using PointNSheep.BakuEngine.Combat.BulletSystem.Core;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace PointNSheep.BakuEngine.Combat.BulletSystem.Utils {
    public class FadeOnBulletKill : MonoBehaviour {
        public float time = .25f;
        private Bullet bullet;
        private SpriteRenderer rend;
        private Light2D light2D;

        private void Awake() {
            rend = GetComponent<SpriteRenderer>();
            light2D = GetComponentInChildren<Light2D>();
            if (bullet == null) {
                bullet = GetComponentInParent<Bullet>();
                bullet.Killed += OnKilled;
            }
        }
        private void Start() {
            if (!bullet.stats.aoeEnabled && bullet.stats.speed > 0) {
                bullet.visuals.fadeOutMovement = true;
                bullet.visuals.killTime = time;
            }
        }
        private void OnKilled(Bullet obj) {
            var tween = DOTween.Sequence();
            tween.Append(rend.DOFade(0, time));
            if(light2D != null)
                tween.Append(light2D.DoIntensity(0, time));
            
            //Instantly fade if AOE 
            if (bullet.stats.aoeEnabled) {
                tween.Complete();
            }
        }
    }
}
