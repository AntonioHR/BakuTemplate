using System;
using TriInspector;
using UnityEngine;
using Random = UnityEngine.Random;

namespace PointNSheep.BakuEngine.Combat.Encounters {
    public class SpawnPoint : MonoBehaviour {
        public string[] tags = Array.Empty<string>();

        public float areaRange = 3;

        private void OnDrawGizmos() {
            Gizmos.color = Color.magenta;
            Gizmos.DrawWireSphere(transform.position, areaRange);
        }
        public Vector3 GeneratePoint() {
            return transform.position + (Vector3)(Random.insideUnitCircle * areaRange);
        }

        // private void OnValidate() {
        //     if (!string.IsNullOrEmpty(groupId) && (tags == null || tags.Length == 0)) {
        //         tags = new[] { groupId };
        //     }    
        // }
    }
}
