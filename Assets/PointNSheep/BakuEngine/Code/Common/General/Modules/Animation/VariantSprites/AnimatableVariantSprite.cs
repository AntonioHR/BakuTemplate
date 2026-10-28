using System;
using TriInspector;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace PointNSheep.BakuEngine.Animation {
    [ExecuteInEditMode] // Ensures the script runs in Editor mode
    public abstract class AnimatableVariantSprite<T, TKey> : MonoBehaviour, IVariant<TKey> where T: VariantSpriteAnimation<TKey>
    {
        public T animationAsset; 
        public SpriteRenderer spriteRenderer;
        
        [SerializeField] private int frameIndex = 0;
        [SerializeField] private TKey key;

        private int lastAnimationIndex =  0;
        private TKey lastKey = default;
        private bool keyInitialized;

        public int FrameIndex
        {
            get => frameIndex;
            set
            {
                if (frameIndex != value)
                {
                    frameIndex = value;
                    UpdateSprite();
                }
            }
        }
        
        public TKey Key
        {
            get => key;
            set
            {
                if (!Equals(key, value) || !keyInitialized) {
                    keyInitialized = true;
                    key = value;
                    UpdateSprite();
                }
            }
        }

        private void Awake() {
            if (!animationAsset.ContainsKey(key)) {
                key = animationAsset.FirstKey;
            }
        }

        private void OnValidate()
        {
#if UNITY_EDITOR
            if(!Application.isPlaying)
                return;
            
            if (animationAsset != null) {
                frameIndex = Mathf.Clamp(frameIndex, 0, animationAsset.FrameLength - 1);
                Undo.RecordObject(this, "Frame Index Validation");
            }
            UpdateSprite();
#endif
        }

        private void LateUpdate()
        {
            // Check if the indices have changed during gameplay
            if (frameIndex != lastAnimationIndex || !Equals(key, lastKey))
            {
                UpdateSprite();
                lastAnimationIndex = frameIndex;
                lastKey = key;
            }
        }

        private void UpdateSprite()
        {
            if(!enabled)
                return;
            if (animationAsset == null || spriteRenderer == null)
            {
                Debug.LogWarning("AnimationData or SpriteRenderer is not assigned.");
                return;
            }
            
            if (frameIndex < 0 || frameIndex > animationAsset.FrameLength) {
                Debug.LogWarning("Invalid animation index.");
                return;
            }
            
            spriteRenderer.sprite = animationAsset[key][frameIndex];
        }
    }

}
