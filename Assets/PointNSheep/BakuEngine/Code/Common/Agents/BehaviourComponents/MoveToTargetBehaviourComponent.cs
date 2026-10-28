using CleverCrow.Fluid.BTs.Tasks;
using CleverCrow.Fluid.BTs.Trees;
using Plugins.Navigation2D;
using PointNSheep.BakuEngine.CharacterControls;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.Agents {
    [RequireComponent(typeof(FlockingSeeker2D))]
    public class MoveToTargetBehaviourComponent : FluidBTBehaviourComponent {
        public Transform target;
        [SerializeField] private float waitTime = 1;
        public bool moveDirectlyToPoint;
        private FlockingSeeker2D _seeker;
        private NavMeshAgent2D _agent;
        protected override void Init()
        {
            _seeker = GetComponent<FlockingSeeker2D>();
            _agent =  GetComponent<NavMeshAgent2D>();
        }
		
        protected override BehaviorTreeBuilder GenerateSubTree() {
            return _seeker.MoveToTargetTree(target, moveDirectlyToPoint);
        }
    }

}
