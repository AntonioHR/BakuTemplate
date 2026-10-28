using System.Collections.Generic;

namespace PointNSheep.BakuEngine.Utils {
    public interface IToggle {
        void SetOn(bool value);
    }
    public static class ToggleUtils
    {
        public static void SetAllTo(this IEnumerable<IToggle> toggles, bool value)
        {
            foreach (var t in toggles)
            {
                t.SetOn(value);
            }
        }
    }
}
