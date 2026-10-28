
using UnityEngine;

namespace PointNSheep.BakuEngine.Utils
{
    public class FollowTransform : MonoBehaviour
    {
        public bool xAxis = true;
        public bool yAxis = true;
        public bool zAxis = true;
        public bool followPosition = true;
        public Transform target;
        private Vector3 startingPosition;

        public Vector3 offset;


        private void Start()
        {
            Refresh();
        }

        private void Update()
        {
            Refresh();
        }
        private void LateUpdate()
        {
            Refresh();
        }

        private void Refresh()
        {
            if (followPosition)
            {
                var targetPos = target.position;
                var pos = new Vector3(
                    xAxis? targetPos.x : transform.position.x,
                    yAxis? targetPos.y : transform.position.y,
                    zAxis? targetPos.z : transform.position.z);
                transform.position = pos + offset;
            }
        }
    }
}