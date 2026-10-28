using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.Combat.CombatStats;
using PointNSheep.BakuEngine.Combat.Hittables;
using PointNSheep.BakuEngine.IdTriggers;
using TriInspector;
using UnityEngine;

namespace PointNSheep.BakuEngine.Combat.Props {
    public class CombatProp : MonoBehaviour {
        [Required]
        public Health health;
        [Required]
        public Hittable hittable;
        [Required]
        public IdTriggerContext idTrigger;
        public float destroyDelay = 0;
        private List<Collider2D> bodyColliders;

        private void Awake() {
            health.Died += OnDead;
            bodyColliders = GetComponents<Collider2D>().Where(c => !c.isTrigger).ToList();
        }
        private void OnDead(Health _) {
            hittable.enabled = false;
            foreach (var col in bodyColliders) 
            {
                col.enabled = false;
            }
            idTrigger.FireTrigger("dead");
            Destroy(gameObject, destroyDelay);
        }
    }
}
