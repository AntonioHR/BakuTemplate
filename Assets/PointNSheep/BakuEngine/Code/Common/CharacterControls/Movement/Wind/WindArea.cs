using TriInspector;
using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls
{
    public class WindArea : MonoBehaviour
    {
        public enum Mode { WindArea, WindCancel }

        public Mode mode;
        [ShowIf(nameof(mode), Mode.WindArea)]
        public Vector2 direction = Vector2.left;
        [ShowIf(nameof(mode), Mode.WindArea)]
        public float strength = 1;

        public Vector2 flowVec => direction * strength;

        private void Start()
        {
            
        }
    }
}