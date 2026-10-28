using PointNSheep.BakuEngine.Utils;
using PointNSheep.Common.Utils;

namespace PointNSheep.BakuEngine.Combat.BulletSystem.Core {
    public class GrantBuffOnKill : KillBehaviourBase {
        public BuffAsset buffAsset;

        protected override void OnTriggered(DamageEventParams eventParams) {
            var shooter = eventParams.bullet.Origin;
            var buffsHolder = shooter.Blackboard.GetByTypeOrComponent<BuffHolder>(shooter.gameObject);
            buffsHolder.AddBuff(buffAsset);
        }
    }

}
