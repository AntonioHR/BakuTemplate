using System.Collections.Generic;

namespace PointNSheep.BakuEngine.Combat.BulletSystem.Core {
    public interface IShot {
        void PrepareShot(ShotContext context);
        
        float EffectivenessEstimateSum { get; }
        float DamageEstimate { get; }
        bool DisableDefaultFx { get; }
        IEnumerable<IShotModifier> GetShotMods(ShotContext context);
    }
}
