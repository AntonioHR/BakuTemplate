using System;
using PointNSheep.BakuEngine.Blackboards;
using PointNSheep.BakuEngine.Combat.CombatStats;
using PointNSheep.BakuEngine.Combat.Hittables;
using PointNSheep.BakuEngine.Combat.ObjectBlackboard;
using PointNSheep.BakuEngine.Core;
using PointNSheep.BakuEngine.Fadeout;

using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls.BasicPlayer { 
    [RequireComponent(typeof(Health))]
    [RequireComponent(typeof(PlayerComboActionsController))]
    [RequireComponent(typeof(PlayerMover))]
    [RequireComponent(typeof(Animator))]
    [RequireComponent(typeof(Hittable))]
    public class TopdownActionPlayer : MonoBehaviour {
        #region Serialized Fields

        public string deadAnimation = "player-dead";

        #endregion
        public PlayerComboActionsController ComboActionsController { get; private set; }
        public PlayerMover mover {get; private  set;}
        public PlayerAim Aim {get; private  set;}
        public Animator animator {get; private  set;}
        public Health health {get; private  set;}
        public Hittable hittable { get; private set; }
        public BlackboardComponent blackboard { get; private set; }
        public bool LockAction => ComboActionsController.LockingAction;

        [SerializeReference]
        private IBehaviour<TopdownActionPlayer>[] behaviours;
        #region Event Functions

        private void Awake() {
            health = GetComponent<Health>();
            ComboActionsController = GetComponent<PlayerComboActionsController>();
            mover = GetComponent<PlayerMover>();
            Aim = GetComponent<PlayerAim>();
            animator = GetComponent<Animator>();
            hittable = GetComponent<Hittable>();
            blackboard = GetComponent<BlackboardComponent>();
            health.Died += OnDead;
            behaviours.InitBehaviours(this);
        }

        #endregion
        public event Action<TopdownActionPlayer> Dead;
        private void OnDead(Health _) {
            ComboActionsController.Deactivate();
            mover.enabled = false;
            Aim.enabled = false;
            Dead?.Invoke(this);
            animator.Play(deadAnimation);
        }
    }

}
