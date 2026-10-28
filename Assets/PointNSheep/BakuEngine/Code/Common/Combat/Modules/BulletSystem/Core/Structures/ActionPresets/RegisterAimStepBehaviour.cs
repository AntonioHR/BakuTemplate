using PointNSheep.BakuEngine.BakuActions;
using PointNSheep.BakuEngine.BakuActions.StepBehaviours.Abstracts;

namespace PointNSheep.BakuEngine.Combat.BulletSystem.Core {
    public class RegisterAimStepBehaviour : StepBehaviourInstanceBase {
        private BulletShooter shooter;
        private IShootDirectionSource _shootDirectionSource;
        private readonly float time;
        private readonly string id;

        public RegisterAimStepBehaviour(string id = "aim", float time = 0) {
            this.time = time;
            this.id = id;
        }
        protected override void Init() {
            shooter = GameObject.GetComponent<BulletShooter>();
            _shootDirectionSource = GameObject.GetComponent<IShootDirectionSource>();
            var dir = _shootDirectionSource.GetDirection(shooter);
            Blackboard[id] = dir;
            
        }
    }
}
