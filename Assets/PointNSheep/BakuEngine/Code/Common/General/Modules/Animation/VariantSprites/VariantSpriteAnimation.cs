using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#if  UNITY_EDITOR
using UnityEditor;

#endif

namespace PointNSheep.BakuEngine.Animation {

    public abstract class VariantSpriteAnimation<TKey> : ScriptableObject
    {
        [System.Serializable]
        public class FrameSet
        {
            public TKey key;
            public Sprite[] frames;
        }

        public FrameSet defaultValue;

        [SerializeField] private FrameSet[] frameSets;
        private Dictionary<TKey, Sprite[]> dictionary;
        private int? lastSize;

        public Sprite[] this[TKey key] {
            get {
                //TODO check why OnEnable for this is not working
                if(dictionary == null)
                    RefreshDictionary();
                
                var result = defaultValue.frames;
                if (key != null && !dictionary.TryGetValue(key, out result)) {
                    Debug.LogWarning($"Key {key} not found. Using Default value");
                }
                return result;
            }
        }

        public bool ContainsKey(TKey key) {
            if(dictionary == null)
                RefreshDictionary();
            if (key == null)
                return true;
            return dictionary.ContainsKey(key);   
        }
        public int FrameLength => frameSets.First().frames.Length;
        public TKey FirstKey => dictionary.Keys.First();

        private void OnEnable() {
            RefreshDictionary();
            lastSize = frameSets.Prepend(defaultValue).Select(f => f.frames.Length).Max();
        }
        private void RefreshDictionary() {

            dictionary = frameSets.ToDictionary(s => s.key, s => s.frames);
        }

        private void OnValidate()
        {
            RefreshDictionary();
            SyncSpriteArrays();
        }

        public void SyncSpriteArrays()
        {
            
#if UNITY_EDITOR
            if (frameSets == null || frameSets.Length == 0)
                return;

            // Find the maximum array size among all animation sets
            int targetSize;
            if (lastSize == null)
                targetSize = frameSets.Prepend(defaultValue).Max(f => f.frames.Length);
            else {
                var changedSet = frameSets.Prepend(defaultValue).FirstOrDefault(f => f.frames.Length != lastSize);
                targetSize = changedSet != null ? changedSet.frames.Length : lastSize.Value;
            }

            // Resize all sprite arrays to match the maximum size
            foreach (var set in frameSets.Prepend(defaultValue))
            {
                if (set.frames == null)
                {
                    set.frames = new Sprite[targetSize];
                }
                else if (set.frames.Length != targetSize)
                {
                    Sprite[] newSprites = new Sprite[targetSize];
                    for (int i = 0; i < targetSize; i++)
                    {
                        if (i < set.frames.Length)
                        {
                            newSprites[i] = set.frames[i];
                        }
                        else
                        {
                            newSprites[i] = null; // Fill with null if the array is expanded
                        }
                    }
                    set.frames = newSprites;
                }
            }
            lastSize = targetSize;
            Undo.RecordObject(this, "Variant Sprite Array updated");
#endif
        }
    }

}
