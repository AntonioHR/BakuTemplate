using PointNSheep.BakuEngine.Combat.Hittables;

namespace PointNSheep.BakuEngine.Combat.Pickups {
    public interface IPickupEffect {
        void OnPickup(Pickup me, Hittable target);
    }
}
