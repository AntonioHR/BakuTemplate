using System;
using PointNSheep.BakuEngine.BakuActions;
using PointNSheep.BakuEngine.CharacterControls.Core;
using PointNSheep.BakuEngine.Combat.CombatStats;
using PointNSheep.BakuEngine.Combat.Hittables;
using PointNSheep.BakuEngine.IdTriggers;
using PointNSheep.BakuEngine.Utils;
using PointNSheep.Common.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls.BasicPlayer {
    public class PlayerHurtReactionBehaviour : IBehaviour<TopdownActionPlayer> {
        public BakuActionNode knockbackAction;
        public BuffAsset buffAsset;
        public Health health;
        [NonSerialized]
        private TopdownActionPlayer target;
        private Vector2 lastHitDir;
        private BuffHolder buffHolder;
        private IdTriggerContext idTriggerContext;

        public void Init(TopdownActionPlayer target) {
            Debug.Assert(this.target == null);
            this.target = target;
            this.target.hittable.TookHit += OnHit;
            buffHolder = this.target.GetComponent<BuffHolder>();
            idTriggerContext = this.target.GetComponent<IdTriggerContext>();
            target.health.OnTookDamage.AddListener(OnDamage);
        }
        private void OnHit(Hitter hitter) {
            lastHitDir = hitter.GetDirection(target.hittable);
            target.blackboard.Blackboard["last_hit_direction"] = lastHitDir;
        }
        private void OnDamage() {
            buffHolder.AddBuff(buffAsset);
            idTriggerContext.FireTrigger("took-damage");
            if(!target.ComboActionsController.BakuActionsRunner.HasAnAction && !target.LockAction)
                target.ComboActionsController.ForcePerform(knockbackAction);
        }
    }
}
