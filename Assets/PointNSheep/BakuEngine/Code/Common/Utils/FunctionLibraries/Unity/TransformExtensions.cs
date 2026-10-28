using UnityEngine;

namespace PointNSheep.BakuEngine.Utils
{
    public static class TransformExtensions
    {

        public static void Flip(this Transform me, bool flipX = true, bool flipY = false, bool flipZ = false)
        {
            me.localScale = new Vector3(flipX ? -me.localScale.x : me.localScale.x,
                flipY ? -me.localScale.y : me.localScale.y,
                flipZ ? -me.localScale.z : me.localScale.z);
        }

        public static Transform[] GetDirectChildren(this Transform transform)
        {
            Transform[] result = new Transform [transform.childCount];

            for (int i = 0; i < result.Length; i++)
            {
                result[i] = transform.GetChild(i);
            }

            return result;
        }

        public static void SetPositionWithoutMovingChildren(this Transform transform, Vector3 target)
        {
            var offset = target - transform.position;

            OffsetPositionWithoutMovingChildren(transform, offset);
        }

        public static void OffsetPositionWithoutMovingChildren(Transform transform, Vector3 offset)
        {
            transform.position += offset;
            foreach (Transform child in transform)
            {
                child.transform.position -= offset;
            }
        }
    }
}
