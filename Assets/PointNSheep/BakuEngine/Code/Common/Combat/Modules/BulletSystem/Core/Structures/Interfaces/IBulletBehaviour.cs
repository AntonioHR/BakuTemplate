using PointNSheep.BakuEngine.Combat.Hittables;

namespace PointNSheep.BakuEngine.Combat.BulletSystem.Core {
    public interface IBulletBehaviour {
        void Register(Bullet bullet);
        void DeRegister(Bullet bullet);
    }

}
