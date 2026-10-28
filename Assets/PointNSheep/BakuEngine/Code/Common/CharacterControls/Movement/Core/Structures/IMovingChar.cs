using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls.Core
{
    public interface IMovingChar
    {
        Rigidbody2D Rigidbody { get; }
        // Vector2 LookVector { get; set; }
        Vector2 LookVector { get; }
        Vector2 Velocity { get; }
        Vector2 GetWindVector();
    }
    public static class MovingCharHelpers
    {
        public static float GetSpeed(this IMovingChar movingChar)
        {
            Vector2 baseVel = movingChar.Velocity;
            Vector2 wind = movingChar.GetWindVector();

            Vector2 result = baseVel - wind;

            //If velocity is smaller than wind
            if(Mathf.Sign(baseVel.x) != Mathf.Sign(result.x))
            {
                result.x = 0;
            }
            if (Mathf.Sign(baseVel.y) != Mathf.Sign(result.y))
            {
                result.y = 0;
            }
            return result.magnitude;
        }
    }
}