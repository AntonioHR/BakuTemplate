using System;
using PointNSheep.BakuEngine.CharacterControls.Core;
using PointNSheep.BakuEngine.Combat.Units;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls {
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(UnitShootCapability))]
    public class StationaryEnemyMovement : MonoBehaviour, IMovingChar {
        private Rigidbody2D rb;
        private UnitShootCapability _shootCapability;
        private IAngleControllable[] angleControllableObjects;

        private void Awake() {
            rb = GetComponent<Rigidbody2D>();
            _shootCapability = GetComponent<UnitShootCapability>();
            angleControllableObjects = GetComponentsInChildren<IAngleControllable>();
        }

        private void Update()
        {
            RefreshAngleObjects();
        }
        private void RefreshAngleObjects()
        {
            float angle = LookVector.ToAngle();
            
            foreach (var angleControllable in angleControllableObjects) {
                angleControllable.SetAngle(angle);   
            }
        }


        public Rigidbody2D Rigidbody => rb;
        public Vector2 LookVector => _shootCapability.FromPivotDirection;
        public Vector2 Velocity => Vector2.zero;
        public Vector2 GetWindVector() => Vector2.zero;
    }
}
