using PointNSheep.BakuEngine.Utils;
using TriInspector;
using UnityEngine;

namespace PointNSheep.BakuEngine.Animation {
    public class VariantParticleSystem<T, TKey> : MonoBehaviour, IVariant<TKey> where T : VariantSpriteAnimation<TKey> {

        [InfoBox("If left empty will be found via GetComponent")]
        public ParticleSystem target;
        public T animationAsset;
        
        [SerializeField] private TKey key;
        public TKey Key {
            get => key;
            set {
                if(Equals(key, value))
                    return;
                key = value;

                OnRefresh();
            }
        }

        private void Start() {
            if (target == null)
                target = GetComponent<ParticleSystem>();
            OnRefresh();
        }
        private void OnRefresh() {
            var ts = target.textureSheetAnimation;

            var sprites = animationAsset[key];

            while(ts.spriteCount > 0)
            {
                ts.RemoveSprite(0);
            }

            for (int i = 0; i < sprites.Length; i++)
            {
                ts.AddSprite(sprites[i]);
            }

            ts.enabled = true;
            ts.startFrame = 0;
            ts.frameOverTime = new ParticleSystem.MinMaxCurve(1, AnimationCurve.Linear(0, 0, 1, 1));
        }
    }
}
