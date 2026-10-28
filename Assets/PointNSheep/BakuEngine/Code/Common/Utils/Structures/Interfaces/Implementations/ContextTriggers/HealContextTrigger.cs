using System;
using PointNSheep.BakuEngine.Combat.CombatStats;
using PointNSheep.BakuEngine.Wait;

namespace PointNSheep.BakuEngine.Utils.ContextTriggers {
    public class HealContextTrigger : ContextCallbackTrigger {
        public int HealAmount = 5;
        public override void Fire(CallbackContext context, Action callback) {
            context.target.GetComponent<Health>().Heal(HealAmount);
            
            AsyncWait.OneFrameThenDo(callback).FireAndForget();
        }
    }
}
