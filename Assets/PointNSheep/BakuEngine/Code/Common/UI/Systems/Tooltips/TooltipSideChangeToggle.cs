using System;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.UI.Tooltips {
    [Serializable]
    public class TooltipSideChangeToggle : IToggle {
        public enum Side { Left, Right }
        public Side positiveSide;
        public RectTransform target;

        public void SetOn(bool value) {
            switch (positiveSide) {
                case Side.Left:
                    if (value) {
                        target.SetToLeftOfParent();
                    } else {
                        target.SetToRightOfParent();
                    }
                    break;
                case Side.Right:
                    if (value) {
                        target.SetToRightOfParent();
                    } else {
                        target.SetToLeftOfParent();
                    }
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }
}
