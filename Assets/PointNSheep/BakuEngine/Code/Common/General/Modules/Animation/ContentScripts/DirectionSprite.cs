using PointNSheep.BakuEngine.Utils;
using TriInspector;
using UnityEngine;

namespace PointNSheep.BakuEngine.Animation {
    [RequireComponent(typeof(SpriteRenderer)), ExecuteAlways]
    public class DirectionSprite : AngleControllableBehaviour {
        #region Serialized Fields

        [Range(0, 360)]
        public float angle = 15.0f;
        public float angleOffset = 0;
        public int indexOffset = 0;
        public Sprite[] sprites = {};

        #endregion
        private SpriteRenderer sr;
        [ShowInInspector, ShowIf(nameof(Valid))]
        private float step;
        private bool validSetup;
        private int spriteCount;


        private bool Valid { get; set; }
        #region Event Functions
        
        public override void SetAngle(float value) {
            angle = value;
        }

        private void Awake() {
            sr = GetComponent<SpriteRenderer>();
            Config();
        }

        private void Update() {
            if (validSetup) {
                RefreshSprite();
            }
        }
        private void OnValidate() {
            Config();
        }

        #endregion
        private void Config() {
            validSetup = sr != null && sprites.Length > 0;
            if (validSetup) {
                spriteCount = sprites.Length;
                step = 360.0f / spriteCount;
            }
        }
        private void RefreshSprite() {
            int index = (Mathf.RoundToInt((angle + angleOffset) / step) + indexOffset) % spriteCount;
            sr.sprite = sprites[index];
        }
    }

}
