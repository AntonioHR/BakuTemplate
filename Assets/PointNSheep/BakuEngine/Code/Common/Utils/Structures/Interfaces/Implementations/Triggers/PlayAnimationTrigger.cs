using System;
using UnityEngine;

namespace PointNSheep.BakuEngine.Utils {
    [Serializable]
    public class PlayAnimationTrigger : ITrigger {
        public Animator animator;
        public string id;
        public void Fire() {
            animator.Play(id, 0, 0);
        }
    }

}
