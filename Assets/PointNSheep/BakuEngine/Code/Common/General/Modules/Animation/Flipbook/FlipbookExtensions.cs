using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls {
    public static class FlipbookExtensions {
        public static void Update(this SpriteRenderer sr, FlipBookAnimation flipbook, Timer timer, float framesPerSecond) {
            sr.sprite = flipbook.sprites[Mathf.FloorToInt(timer.ElapsedSeconds * framesPerSecond) % flipbook.sprites.Count];
        }
    }
}
