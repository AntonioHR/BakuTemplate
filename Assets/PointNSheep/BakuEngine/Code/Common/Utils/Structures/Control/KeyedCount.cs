using System.Collections.Generic;
using System.Linq;

namespace PointNSheep.BakuEngine.Utils {
    public class KeyedCount {
        private readonly HashSet<object> keys = new();
        public bool IsUp => keys.Any();

        public bool Add(object key) {
            bool hadAny = IsUp;
            keys.Add(key);
            return !hadAny && IsUp;
        }
        public bool Remove(object key)
        {
            bool hadAny = IsUp;
            keys.Remove(key);
            return hadAny && !IsUp;
        }
    }
}
