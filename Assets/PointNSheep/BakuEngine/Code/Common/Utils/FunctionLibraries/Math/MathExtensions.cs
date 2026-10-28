using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using Random = UnityEngine.Random;

namespace PointNSheep.BakuEngine.Utils
{
    public static class MathExtensions
    {
        public static float ToAngle(this Vector2 dir) {
            return (Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + 360) % 360;
        }

        public static float GetInverseLerpProjection(Vector2 from, Vector2 to, Vector2 curr)
        {
            Vector2 dir = to - from;
            float lerp = Vector2.Dot(curr - from, dir) / dir.sqrMagnitude;
            return Mathf.Clamp01(lerp);
        }
        public static Vector2 AngleToUnitVector(this float angleDegrees) {
            return new Vector2(Mathf.Cos(angleDegrees * Mathf.Deg2Rad), Mathf.Sin(angleDegrees * Mathf.Deg2Rad));
        }
        
        public static Vector3 WithX(this Vector3 me, float x)
        {
            return new Vector3(x, me.y, me.z);
        }
        public static Vector3 WithY(this Vector3 me, float y)
        {
            return new Vector3(me.x, y, me.z);
        }
        public static Vector3 WithZ(this Vector3 me, float z)
        {
            return new Vector3(me.x, me.y, z);
        }
        public static Vector3 FlipX(this Vector3 me)
        {
            return new Vector3(-me.x, me.y, me.z);
        }
        public static Vector3 FlipY(this Vector3 me)
        {
            return new Vector3(me.x, -me.y, me.z);
        }
        public static Vector3 FlipZ(this Vector3 me)
        {
            return new Vector3(me.x, me.y, -me.z);
        }

        public static Vector2 WithX(this Vector2 me, float x)
        {
            return new Vector2(x, me.y);
        }
        public static Vector2 WithY(this Vector2 me, float y)
        {
            return new Vector2(me.x, y);
        }
        public static Vector2 FlipX(this Vector2 me)
        {
            return new Vector2(-me.x, me.y);
        }
        public static Vector2 FlipY(this Vector2 me)
        {
            return new Vector2(me.x, -me.y);
        }
        public static Vector3 To3D(this Vector2 me, float z)
        {
            return new Vector3(me.x, me.y, z);
        }

        public static Vector3 Signs(this Vector3 me)
        {
            return new Vector3(Mathf.Sign(me.x), Mathf.Sign(me.y), Mathf.Sign(me.z));
        }

        public static Vector2 RotatedByRandom(this Vector2 vec, float range)
        {
            float angle = UnityEngine.Random.Range(-range, range);
            Quaternion rot = Quaternion.AngleAxis(angle, Vector3.forward);
            return rot * vec;
        }

        public static Bounds ExpandY(this Bounds b, float amount, float pivot)
        {
            float upAmount = (1 - pivot) * amount;
            float downAmount = pivot * amount;

            var result = b;
            result.max += Vector3.up * upAmount;
            result.min += Vector3.down * downAmount;

            return result;
        }
        public static Bounds ExpandYByMinValue(this Bounds b, float minAmount, float pivot)
        {
            float minMul = Mathf.Min(pivot, 1 - pivot);

            float amount = minAmount / minMul;
            float upAmount = (1 - pivot) * amount;
            float downAmount = pivot * amount;

            var result = b;
            result.max += Vector3.up * upAmount;
            result.min += Vector3.down * downAmount;

            return result;
        }

        public static Vector2 Rot90(this Vector2 vec, bool clockwise = true)
        {
            return clockwise ? new Vector2(-vec.y, vec.x) : new Vector2(vec.y, -vec.x);
        }
        
        
        public static Quaternion RandomRotate(float range)
        {
            return range == 0
                ? Quaternion.identity
                : Quaternion.AngleAxis(range * Random.Range(-1.0f, 1.0f), Vector3.forward);
        }

        public static Vector2[] CreateSpreadPattern(Vector2 baseDirection, float arc, int points, float offset = 0)
        {
            if (points == 0)
                return new Vector2[0];
            if (points == 1)
                return new Vector2[] { baseDirection };

            bool fullCircle = Mathf.Approximately(arc, 360);

            var result = new Vector2[points];
            Vector2 start = Quaternion.AngleAxis(offset -(arc / 2), Vector3.forward) * baseDirection;
            float angleStep = arc / (fullCircle ? points : (points - 1));
            for (int i = 0; i < points; i++)
            {
                result[i] = (Quaternion.AngleAxis(i * angleStep, Vector3.forward) * start);
            }
            return result;
        }
        public static Vector2 WithRandomSpread(this Vector2 baseVec, float randomSpread) {
            return Quaternion.AngleAxis(Random.Range(-randomSpread, randomSpread), Vector3.forward) * baseVec;
        }

        public static Rect GetWorld2DOrthoCamRect(this Camera camera)
        {
            Debug.Assert(camera.orthographic);
            Debug.Assert(camera.transform.rotation == Quaternion.identity);
            Vector2 v1 = camera.ViewportToWorldPoint(new Vector3(0, 0, 0));
            Vector2 v2 = camera.ViewportToWorldPoint(new Vector3(1, 1, 0));

            return Rect.MinMaxRect(v1.x, v1.y, v2.x, v2.y);
        }

        public static Vector2 RandomPositionInView(this Camera cam, float margin = .5f)
        {
            var rect = cam.GetWorld2DOrthoCamRect();

            return rect.RandomPositionInRect(margin);
        }
        public static Vector2 RandomPositionInRect(this Rect rect, float margin = 0)
        {

            return new Vector2(UnityEngine.Random.Range(rect.xMin + margin, rect.xMax - margin),
                UnityEngine.Random.Range(rect.yMin +margin, rect.yMax - margin));
        }

        public static IEnumerable<float> ScalePattern(this AnimationCurve spawnCurve, int size)
        {
            for (int i = 0; i < size; i++)
            {
                yield return spawnCurve.Evaluate(i / (float)size);
            }
        }
        
        public static Vector3 ToVector3(this float3 float3)=> new Vector3(float3.x, float3.y, float3.z);
        public static float3 ToFloat3(this Vector3 vector3)=> new float3(vector3.x, vector3.y, vector3.z);

        //Using this to get a "horizontalness" of an angle from 0 to 1. This adds up to 1 with the vertical version
        public static float HorizontalAngleComponent(this float angle)
        {
            return Mathf.Cos(angle * Mathf.Deg2Rad) * Mathf.Cos(angle * Mathf.Deg2Rad);
        }
        //Using this to get a "verticalness" of an angle from 0 to 1
        public static float VerticalAngleComponent(this float angle)
        {
            return Mathf.Sin(angle * Mathf.Deg2Rad) * Mathf.Sin(angle * Mathf.Deg2Rad);
        }

        public static Vector2 RectBorderDistance(Vector2 vector, Rect rect)
        {
            var normalizedPos = Rect.PointToNormalized(rect, vector);

            var borderDistanceX = normalizedPos.x > .5f ? Mathf.Abs(1 - normalizedPos.x) : Mathf.Abs(normalizedPos.x);
            var borderDistanceY = normalizedPos.y > .5f ? Mathf.Abs(1 - normalizedPos.y) : Mathf.Abs(normalizedPos.y);

            return new Vector2(borderDistanceX, borderDistanceY);
        }

        public static Vector2 MoveOrSnap2D(this Vector2 position, Vector2 target, ref Vector3 velocity,
            float snapThreshold) => MoveOrSnap(position, target, ref velocity, snapThreshold);
        public static Vector3 MoveOrSnap(this Vector3 position, Vector2 target, ref Vector3 velocity, float snapThreshold)
        {
            if (Vector3.Distance(position, target) > snapThreshold)
            {
                velocity = Vector3.zero;
                return target;
            }
            else
            {
                return Vector3.SmoothDamp(position, target,
                    ref velocity, .1f);
            }   
        }
    }
}
