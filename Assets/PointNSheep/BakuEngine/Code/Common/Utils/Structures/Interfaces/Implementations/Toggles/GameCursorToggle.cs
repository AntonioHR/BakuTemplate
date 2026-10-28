using System;
using UnityEngine;

namespace PointNSheep.BakuEngine.Utils {
    [Serializable]
    public class GameCursorToggle : IToggle {
        
        public void SetOn(bool value) {
            
            Cursor.visible = value;
        }
    }
}
