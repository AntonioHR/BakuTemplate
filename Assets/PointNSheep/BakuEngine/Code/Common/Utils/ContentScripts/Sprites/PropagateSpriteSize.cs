using System;
using System.Linq;
using TriInspector;
using UnityEngine;
using UnityEngine.Serialization;

namespace PointNSheep.BakuEngine.Utils
{
    public class PropagateSpriteSize : MonoBehaviour
    {
        public SpriteRenderer self;
        public SpriteRenderer[] targets;
        public ColliderTarget[] colliderTargets;
            
        [Serializable]
        public class ColliderTarget
        {
            public Vector2 scaling = new Vector2(1, 1);
            public Vector2 margin = new Vector2(0, 0);
            public bool autoOffset = false;
            [FormerlySerializedAs("scaledBase")] public Vector2 scaledOffset = new Vector2(0, 0);
            public BoxCollider2D target;
        }


        [Button]
        public void Refresh()
        {
            if(self != null)
            {
                Vector2 myScale = self.sprite.bounds.size;
                foreach (var target in targets)
                {
                    Vector2 tScale = target.sprite.bounds.size;
                    Vector2 scale = new Vector2(tScale.x / myScale.x, tScale.y / myScale.y);
                    target.size = self.size * scale;
                }

                foreach (var target in colliderTargets.Where(t=>t.target != null))
                {
                    target.target.size = (self.size * target.scaling) - target.margin;
                    if (target.autoOffset)
                    {
                        target.target.offset = self.size * target.scaledOffset;
                    }
                }
            }
        }
    }
}