using System;
using PointNSheep.BakuEngine.Combat.BulletSystem.Core;
using PointNSheep.BakuEngine.Combat.Hittables;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace PointNSheep.BakuEngine.Combat.CombatStats.BulletBehaviours {
    public class SetupBulletVisualsBehaviour  : IBulletBehaviour {
        public SpriteRenderer spriteMain;
        public SpriteRenderer spriteOutline;
        public Light2D mainLight;
        public BulletShapeAsset defaultShape;
        public ElementToggleEffect[] elementEffects;
        public GameObject[] deactivateOnKill;
        public Behaviour[] disableOnKill;
        public SpriteRenderer[] disableSpritesOnKill;
        public ParticleSystem[] stopParticlesOnKill;
        public bool applyColorsToSprites = false;

        [Serializable]
        public class ElementToggleEffect {
            public BulletShapeAsset.ElementIds element;
            public GameObject[] gameObjects;
        }
        public void Register(Bullet bullet) {
            bullet.Shot += OnShot;
            bullet.Killed += OnKilled;
        }
        private void OnKilled(Bullet obj) {
            if (!obj.visuals.keepSpriteOnKill) {
                foreach (var target in deactivateOnKill) {
                    if(target != null)
                        target.SetActive(false);
                }
                foreach (var target in disableOnKill) {
                    if(target != null)
                        target.enabled = false;
                }
                foreach (var target in disableSpritesOnKill) {
                    if(target != null)
                        target.enabled = false;
                }
                foreach (var target in stopParticlesOnKill) {
                    target.Stop(withChildren:true, ParticleSystemStopBehavior.StopEmitting);
                }
                mainLight.enabled = false;
            }
        }
        private void OnShot(Bullet bullet) {
            var v = bullet.visuals;
            if(mainLight != null)
                mainLight.color = v.mainColor;


            if (applyColorsToSprites) {
                spriteMain.color = v.mainColor;
                spriteOutline.color = v.secondaryColor;
            }
            var shape = v.shape ? v.shape : defaultShape;
            if (shape != null ) {
                spriteMain.sprite = shape.variants[v.spriteShapeVariant];
            }
            foreach (var fx in elementEffects) {
                bool show = (int)fx.element == v.spriteShapeVariant;
                foreach (var go in fx.gameObjects) {
                    go.SetActive(show);
                }
            }
        }
        public void DeRegister(Bullet bullet) {
            bullet.Shot -= OnShot;
            bullet.Killed -= OnKilled;
        }
    }
}
