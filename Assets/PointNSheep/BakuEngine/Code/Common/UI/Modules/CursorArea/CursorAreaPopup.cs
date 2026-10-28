using PointNSheep.BakuEngine.CharacterControls;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.UI.CursorArea {
    public class CursorAreaPopup  : PopupView {
        
        [SerializeField] private PlayerAimCursor cursorPrefab;
        // [SerializeField] private UIFollowObject cursorPrefab;


        public PlayerAimCursor SpawnCursor() {
            return Instantiate(cursorPrefab, transform);
        }
    }
}
