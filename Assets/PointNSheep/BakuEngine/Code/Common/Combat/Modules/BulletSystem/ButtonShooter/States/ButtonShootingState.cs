using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.CharacterControls;
using PointNSheep.BakuEngine.CharacterControls.Core;
using PointNSheep.BakuEngine.Combat.BulletSystem.Core;
using PointNSheep.BakuEngine.FloatingMessage;
using PointNSheep.BakuEngine.Utils;
using PointNSheep.Common.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.Combat.BulletSystem.ButtonShooter {
    public class ButtonShootingState : PlayerActionsStateMachine.StateBase {
        
        private ButtonShooterStatus shootingStatus;
            
        private Queue<IShot> shotSequenceQueue = new Queue<IShot>();
        private IntervalTimer sequenceIntervalTimer;
        private BulletShooter shooter;
        private Vector2 shootDirection;
        private ButtonShootWeapon weapon;
        private readonly string endInput;
        private readonly ButtonShootWeapon defaultWeapon;
        private float fireRate;
        private IMovingChar mover;
        private  BulletAttackBlueprint Attack => weapon.attack;


        public override bool IsActionAllowed(PlayerActionNodeBase action, ActionContext context) {
            return shotSequenceQueue.Count == 0;
        }
        public ButtonShootingState(string shotEndInput, ButtonShootWeapon defaultWeapon) {
            this.endInput = shotEndInput;
            this.defaultWeapon = defaultWeapon;
        }
        protected override void Begin() {
            shootingStatus = Context.GetComponent<ButtonShooterStatus>();
            mover = Context.GetComponent<IMovingChar>();
            if (shootingStatus == null) {
                shootingStatus = Context.gameObject.AddComponent<ButtonShooterStatus>();
            }

            weapon = shootingStatus.Weapon != null ? shootingStatus.Weapon : defaultWeapon;

            shootingStatus.WeaponChanged += OnWeaponChange;

            shooter = Context.GetComponent<BulletShooter>();
            sequenceIntervalTimer = IntervalTimer.CreateAvailable(Attack.shotInterval);
            

            shootingStatus.FireRateMod.Refreshed += RefreshFireRate;
            RefreshFireRate();
        }
        private void RefreshFireRate() {
            fireRate = CalculateFireRate();
        }
        private float CalculateFireRate() {
            return shootingStatus.FireRateMod.ApplyAsModifiers(weapon.fireRate);
        }
        protected override void OnEnd() {
            shootingStatus.FireRateMod.Refreshed -= RefreshFireRate;
            shootingStatus.WeaponChanged -= OnWeaponChange;
        }
        private void OnWeaponChange() {
            ExitToIdle();
        }
        public override void Update() {
            if (shotSequenceQueue.Count > 0) {
                UpdateShotSequence();
            } else {
                UpdateShootCheck();
                
                CheckReleased();
            }
        }
        private void UpdateShotSequence() {
            if (sequenceIntervalTimer.Available) {
                mover.Rigidbody.AddForce(-shootDirection * weapon.fireKnockback, ForceMode2D.Impulse);
                shooter.Shoot(shotSequenceQueue.Dequeue(), shootDirection, shootingStatus.BaseShotBulletBehaviours, shootingStatus.ShotMods.ToArray());
                if (shotSequenceQueue.Count > 0) {
                    sequenceIntervalTimer.OnTriggered();
                } else {
                    if(!shootingStatus.clip.IsEmpty)
                        shootingStatus.lastShotTimer.OnTriggered(1.0f/fireRate);
                    else {
                        // FloatingMessageManager.Instance.SpawnMessage("Reloading", Context.transform);
                        ExitToIdle();
                    }
                }
            }
        }
        private void UpdateShootCheck() {
            if (shootingStatus.lastShotTimer.Available) {
                BeginShooting();
            }
        }
        private void BeginShooting() {
            shootingStatus.clip.SpendOne();
            shotSequenceQueue = new Queue<IShot>(weapon.attack.BuildSequence());
            shootDirection = Context.AimInputSource.Direction;
            sequenceIntervalTimer.ResetToAvailable();
            UpdateShotSequence();
        }
        private void CheckReleased() {
            if (!Context._inputRunnerCache.IsHeld(endInput)) {
                base.ExitToIdle();
            }
        }
    }

}
