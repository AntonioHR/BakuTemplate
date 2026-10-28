using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls
{
    public interface IFlockingTarget
    {
        Vector3 position { get; }
    }

    public class TransformTarget : IFlockingTarget
    {
        private Transform transform;

        public TransformTarget(Transform transform)
        {
            this.transform = transform;
        }

        public Vector3 position => transform.position;
    }

    public class PositionTarget : IFlockingTarget
    {
        private Vector3 _pos;

        public PositionTarget(Vector3 pos)
        {
            _pos = pos;
        }

        public Vector3 position => _pos;
    }

    public static class FlockingTargetHelpers
    {
        public static PositionTarget ToFlockingTarget(this Vector3 me)
        {
            return new PositionTarget(me);
        }
        public static TransformTarget ToFlockingTarget(this Transform me)
        {
            if (me == null)
                return null;
            return new TransformTarget(me);
        }
    }
}