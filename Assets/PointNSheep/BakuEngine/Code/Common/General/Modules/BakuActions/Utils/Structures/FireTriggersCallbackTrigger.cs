using System;
using PointNSheep.BakuEngine.Utils;
using PointNSheep.BakuEngine.Wait;
using UnityEngine;

namespace PointNSheep.BakuEngine.BakuActions {
    [Serializable]
    public class FireTriggersCallbackTrigger : ICallbackTrigger {

        public float wait = 0;
        [SerializeReference]
        public ITrigger[] triggers;
        public void Fire(Action callback) {
            foreach (var t in triggers) {
                t.Fire();
            }
            
            if(wait <= 0)
                AsyncWait.OneFrameThenDo(callback);
            else {
                AsyncWait.ForSecondsThenDo(wait, callback);
            }
        }
    }


}
