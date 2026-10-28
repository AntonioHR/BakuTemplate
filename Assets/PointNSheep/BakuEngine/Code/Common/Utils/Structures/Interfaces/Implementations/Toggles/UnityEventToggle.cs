using System;
using UnityEngine.Events;

namespace PointNSheep.BakuEngine.Utils {
    [Serializable]
    public class UnityEventToggle : IToggle {
        public UnityEvent OnActive;
        public UnityEvent OnInactive;
        public void SetOn(bool value) {
            if(value)
                OnActive.Invoke();
            else {
                OnInactive.Invoke();
            }
        }
    }


}
