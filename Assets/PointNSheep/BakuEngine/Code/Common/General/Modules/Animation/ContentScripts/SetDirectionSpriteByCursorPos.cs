using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PointNSheep.BakuEngine.Animation {
    public class SetDirectionSpriteByCursorPos : MonoBehaviour {
        private DirectionSprite dirSprite;
        public InputActionReference cursorRef;
        private Camera mainCam;
        private void Awake() {
            dirSprite = GetComponent<DirectionSprite>();
            mainCam = Camera.main;
        }
        private void Update() {
            var screenPos = cursorRef.action.ReadValue<Vector2>();

            Vector2 worldPos = mainCam.ScreenToWorldPoint(screenPos);

            var dir = worldPos - (Vector2)transform.position;
            dirSprite.angle = dir.ToAngle();
        }
    }
}
