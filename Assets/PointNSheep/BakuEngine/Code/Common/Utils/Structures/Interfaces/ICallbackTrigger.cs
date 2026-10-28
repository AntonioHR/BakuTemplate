using System;
using UnityEngine;

namespace PointNSheep.BakuEngine.Utils {
    public interface ICallbackTrigger {
        void Fire(Action callback);
    }
    
    
    public interface ICallbackTrigger<out T> {
        void Fire(Action<T> callback);
    }



}
