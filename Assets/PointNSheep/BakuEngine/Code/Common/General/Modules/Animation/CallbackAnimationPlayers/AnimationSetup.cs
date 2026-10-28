using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PointNSheep.BakuEngine.Animation
{
    [CreateAssetMenu(menuName="Common/AnimationSetup")]
    public class AnimationSetup : ScriptableObject
    {
        [Serializable]
        public class Entry
        {
            public string id;
            public AnimationClip clip;
            public float speed = 1;
        }

        public Entry[] entries;

        public Dictionary<string, AnimationClip> BuildDict()
        {
            return entries.ToDictionary(c => c.id, c => c.clip);
        }
    }
}