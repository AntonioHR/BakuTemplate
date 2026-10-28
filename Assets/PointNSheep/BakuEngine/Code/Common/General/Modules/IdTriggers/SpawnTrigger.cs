using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.IdTriggers {
    public class SpawnTrigger : BakuTriggerBase
    {
        public GameObject prefab;
        public bool inheritFlip = false;
        public Transform parent;

        public Transform followTarget;

        public Vector3 offset;
        protected override void OnTriggered() {
            var spawned = Instantiate(prefab, transform.position, transform.rotation, parent);
            if (inheritFlip)
            {
                spawned.transform.localScale = Vector3.Scale(spawned.transform.localScale, transform.lossyScale.Signs());
            }

            if (followTarget != null)
            {
                var follow = spawned.AddComponent<FollowTransform>();
                follow.target = followTarget;
                follow.offset = offset;
            }
        }
    }
}
