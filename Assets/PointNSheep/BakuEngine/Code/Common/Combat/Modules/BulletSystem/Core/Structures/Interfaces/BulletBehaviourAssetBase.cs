using PointNSheep.BakuEngine.Combat.Hittables;
using UnityEngine;

namespace PointNSheep.BakuEngine.Combat.BulletSystem.Core {
    public abstract class BulletBehaviourAssetBase : ScriptableObject, IBulletBehaviour {
        public abstract void Register(Bullet bullet);
        public abstract void DeRegister(Bullet bullet);
    }
}
