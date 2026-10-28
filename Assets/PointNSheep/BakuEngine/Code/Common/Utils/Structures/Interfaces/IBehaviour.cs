using System.Collections.Generic;

namespace PointNSheep.BakuEngine.Utils {
    public interface IBehaviour<in T> {
        void Init(T target);
    }

    public static class BehaviourUtils {
        
        public static void InitBehaviours<T>(this IEnumerable<IBehaviour<T>> behaviours, T obj) {
            foreach (var b in behaviours) {
                b.Init(obj);
            }
        }
    }


}
