using UnityEngine;

namespace PointNSheep.BakuEngine.Utils {
    
    //TODO refactor to be an ISource<GameObject> (Requires finding usages and adapting them
    public interface IGameObjectSource {
        public GameObject Target { get; }
    }


}
