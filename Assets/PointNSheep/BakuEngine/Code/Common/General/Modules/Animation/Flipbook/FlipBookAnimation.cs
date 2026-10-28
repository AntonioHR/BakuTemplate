using System;
using System.Collections.Generic;
using TriInspector;
using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls {
    [Serializable]
    public class FlipBookAnimation {
        [InlineProperty, HideLabel, TableList]
        public List<Sprite> sprites;

        public Sprite GetFrame(float time, float framesPerSecond = 15) => 
            GetFrame(Mathf.FloorToInt(time * framesPerSecond));
        public Sprite GetFrame(int animationFrame)
        {
            if (sprites == null || sprites.Count == 0) return null;
            return sprites[animationFrame % sprites.Count];
        }
    }
}
