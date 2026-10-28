using PointNSheep.BakuEngine.BakuActions;
using PointNSheep.BakuEngine.CharacterControls;
using PointNSheep.BakuEngine.Combat.Hittables;
using UnityEngine;

namespace PointNSheep.BakuEngine.Combat.Pickups {
    [RequireComponent(typeof(Hitter))]
    public class Pickup : MonoBehaviour {

        [SerializeReference]
        public IPickupEffect[] pickupEffects;
        public BakuActionNode pickupAction;
        private Hitter hitter;
        private void Awake() {
            hitter = GetComponent<Hitter>();
            hitter.HitSomething += OnHit;
        }
        private void OnHit(Hittable obj) {
            foreach (var effect in pickupEffects) {
                effect.OnPickup(this, obj);
            }
            OnConsumed();
        }
        private void OnConsumed() {
            hitter.enabled = false;
            if (pickupAction != null) {
                GetComponent<BakuActionsRunner>().Run(pickupAction, ActionFinished);
            }
            Cleanup();
        }
        private void ActionFinished(bool obj) {
            Cleanup();
        }
        private void Cleanup() {

            Destroy(gameObject);
        }
    }

}
