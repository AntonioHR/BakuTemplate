using PointNSheep.BakuEngine.Interactables;
using PointNSheep.BakuEngine.Utils;

namespace PointNSheep.BakuEngine.Combat.Hittables {
    public class Hitbox : ScriptFor<Hittable>, IProxyFor<Hittable> {

        public Hittable Owner => Target;
        protected override void OnInit() {
            
        }
    }
}
