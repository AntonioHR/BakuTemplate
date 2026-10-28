using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls.Core.Behaviours {
    public class ResetAnimationToIdle : IBehaviour<PlayerComboActionsController> {
        public Animator animator;
        public string idleId;
        public void Init(PlayerComboActionsController target) {
            target.BecameIdle += OnIdle;
        }
        public void OnIdle() {
            animator.Play(idleId);
        }
    }
}
