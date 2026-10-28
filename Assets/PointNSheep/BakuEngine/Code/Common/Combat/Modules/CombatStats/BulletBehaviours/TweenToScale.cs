using System;
using DG.Tweening;
using PointNSheep.BakuEngine.Combat.BulletSystem.Core;
using PointNSheep.BakuEngine.Combat.Hittables;
using UnityEngine;

namespace PointNSheep.BakuEngine.Combat.CombatStats.BulletBehaviours {
    public class TweenToScale  : IBulletBehaviour {
        public enum StartingPointMode {
            Fixed,
            Relative
        }

        public StartingPointMode startMode;
        public float startingPoint = .25f;
        public AnimationCurve easing = AnimationCurve.Linear(0, 0, 1, 1);
        public void Register(Bullet bullet) {
            bullet.Shot += OnShoot;
        }
        public void DeRegister(Bullet bullet) {
            bullet.Shot -= OnShoot;
        }
        private void OnShoot(Bullet obj) {
            var endScale = obj.transform.localScale;
            var startScale = CalculateStart(endScale);
            obj.transform.localScale = startScale;
            obj.transform.DOScale(endScale, obj.Duration);
        }
        private Vector3 CalculateStart(Vector3 endScale) {
            switch (startMode) {

                case StartingPointMode.Fixed:
                    return Vector3.one * startingPoint;
                case StartingPointMode.Relative:
                    return Vector3.Lerp(Vector3.one, endScale, startingPoint);
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }

}
