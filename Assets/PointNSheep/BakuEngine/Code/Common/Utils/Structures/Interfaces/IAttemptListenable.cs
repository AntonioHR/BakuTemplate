using System;

namespace PointNSheep.BakuEngine.Utils {
    public interface IAttemptListenable {
        event Action<bool> AttemptComplete;
    }
}
