using System;
using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using UnityEngine;

#region UNITY_EDITOR
using UnityEditor;
#endregion

namespace PointNSheep.BakuEngine.Animation {
    [ExecuteInEditMode] // Ensures the script runs in Editor mode
    public abstract class MultiAnimatableVariantSprite<T, TKey> : MonoBehaviour, IVariant<TKey> where T: VariantSpriteAnimation<TKey>
    {
        [SerializeField] GenericDictionary<string, T> animationAssets; 
        [SerializeField] SpriteRenderer spriteRenderer;


        [SerializeField] private int frameIndex = 0;
        [SerializeField] private TKey key;
        [SerializeField] private int animationIndex;
        

        private int lastFrameIndex =  0;
        private int lastAnimationIndex =  0;
        private TKey lastKey = default;
        private string[] animationOptions;
        private T currentAsset;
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
        
        
        [Dropdown(nameof(animationOptions))]
        [TriInspector.ShowInInspector]
        public string AnimationId
        {
            get => animationOptions[animationIndex];
            set {
                var index = Array.IndexOf(animationOptions, value);
                if (index >= 0) {
                    animationIndex = index;
                }
                UpdateSprite();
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
            Initialize();
        }
        private void Initialize() {

            animationOptions = animationAssets.Keys.ToArray();
            lastFrameIndex = -1;
            lastAnimationIndex = -1;
        }
        private void Start() {
        }

        private void OnValidate() {
                
    #if UNITY_EDITOR
            if(!Application.isPlaying)
                return;
            animationOptions = animationAssets.Keys.ToArray();
            
            if (currentAsset != null) {
                frameIndex = Mathf.Clamp(frameIndex, 0, currentAsset.FrameLength - 1);
                Undo.RecordObject(this, "Frame Index Validation");
            }
            UpdateSprite();
    #endif
        }


        private void LateUpdate()
        {
            // Check if the indices have changed during gameplay
            if (animationIndex != lastAnimationIndex || frameIndex != lastFrameIndex || !Equals(key, lastKey))
            {
                UpdateSprite();
                lastAnimationIndex = animationIndex;
                lastFrameIndex = frameIndex;
                lastKey = key;
            }
        }

        private void UpdateSprite()
        {
            if(!enabled)
                return;
            if (animationOptions == null)
                Initialize();
            
            UpdateAnimationAsset();

            if (currentAsset == null || spriteRenderer == null)
            {
                Debug.LogWarning("AnimationData or SpriteRenderer is not assigned.");
                return;
            }
            
            if (frameIndex < 0 || frameIndex > currentAsset.FrameLength) {
                Debug.LogWarning("Invalid animation index.");
                return;
            }
            
            spriteRenderer.sprite = currentAsset[key][frameIndex];
        }
        private void UpdateAnimationAsset() {

            if (animationIndex < 0 || animationIndex > animationOptions.Length) {
                Debug.LogWarning("Invalid animation index.");
            }

            currentAsset = animationAssets[animationOptions[animationIndex]];
        }
    }

}
