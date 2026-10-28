using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls.Core
{
    public static class MovementUtils
    {
        
        public static void DoMovementFixedUpdate(this IMovingChar character, float targetSpeed, Vector2 direction, Vector2 wind, out Vector2 lookDirection, float forceScale = 15)// = default(Vector2))
        {
            lookDir = character.LookVector;
            DoMovementFixedUpdate(character, targetSpeed, direction, wind, forceScale);
            lookDirection = lookDir;
        }
        private static void DoMovementFixedUpdate(this IMovingChar character, float targetSpeed, Vector2 direction, Vector2 wind, float forceScale = 15)// = default(Vector2))
        {
            _targetSpeed = targetSpeed;
            _moveForce = targetSpeed * forceScale;
            _char = character;
            _input = direction;
            _wind = wind;
            _rb = _char.Rigidbody;
            FixedUpdate();
        }

        private const float FrictionBoost = 3f;
        private const float TimeToMaxWind = 1;

        #region Movement Implementation

        #region ref helpers
        private static IMovingChar _char;
        private static Vector2 _input;
        private static Vector2 _wind;
        private static float _targetSpeed;
        private static float _moveForce;
        private static Rigidbody2D _rb;
        private static Vector2 lookDir;

        #endregion


        
        private static void FixedUpdate()
        {
            Move();
            ApplyWind();
            ApplyFriction();
            CheckFacing();
        }

        private static void CheckFacing()
        {
            if (_input.magnitude != 0)
            {
                lookDir = _input.normalized;
            }
        }

        private static void Move()
        {
            _rb.AddForce(_input * _moveForce, ForceMode2D.Force);
        }

        private static void ApplyWind()
        {
            _rb.AddForce(_wind / TimeToMaxWind, ForceMode2D.Force);
        }


        private static void ApplyFriction()
        {
            if (_rb.linearVelocity.magnitude < _targetSpeed && _input == Vector2.zero && _wind == Vector2.zero)
            {
                FullStop();
            }
            else
            {
                ApplyBrake();
            }
            float speedCap = _targetSpeed;

            float windProjected = Vector2.Dot(_wind, _rb.linearVelocity.normalized);
            speedCap += windProjected;

            //Change for wind usage
            if (_rb.linearVelocity.magnitude > speedCap)
            {
                float boostT = (_rb.linearVelocity.magnitude / _targetSpeed) - 1;
                float boost = Mathf.Lerp(1, FrictionBoost, boostT);
                _rb.AddForce(-_rb.linearVelocity.normalized * (_moveForce * boost));
            }
        }

        private static void FullStop()
        {
            _rb.linearVelocity = Vector2.zero;
        }

        private static void ApplyBrake()
        {
            Vector2 brakeForce = -_rb.linearVelocity.normalized * _moveForce;

            //Change for wind usage
            if (_input.x != 0)
                brakeForce.x = 0;
            if (_input.y != 0)
                brakeForce.y = 0;

            if(_wind.x != 0 && Mathf.Approximately(Mathf.Sign(_rb.linearVelocity.x), Mathf.Sign(_wind.x)))
            {
                float pow = Mathf.InverseLerp(_wind.x, _wind.x * 1.2f, _rb.linearVelocity.x);

                brakeForce.x *= pow;
            }

            if (_wind.y != 0 &&  Mathf.Approximately(Mathf.Sign(_rb.linearVelocity.y) , Mathf.Sign(_wind.y)))
            {

                float pow = Mathf.InverseLerp(_wind.y, _wind.y * 1.05f, _rb.linearVelocity.y);
                brakeForce.y *= pow;
            }

            _rb.AddForce(brakeForce);
        }
        #endregion
    }
}