using System;
using System.Collections.Generic;
using PointNSheep.BakuEngine.Interactables;
using TriInspector;
using Unity.Cinemachine;
using UnityEngine;

namespace PointNSheep.BakuEngine.Combat.Hittables
{
    public class Hitter : ObjectTrigger<Hittable> {
        public const string ObstacleTag = "Obstacle";
        public const string ClearTag = "Clear";
        
        private HashSet<Hittable> hits = new HashSet<Hittable>();
        public event Action<Hittable> HitSomething;
        public event Action<GameObject> BlockedByObstacle;
        public event Action<GameObject> Cleared;
        
        
        public Vector2? Direction { get; set; }
        
        [System.Flags]
        public enum Teams
        {
            Player = 1,
            Enemy = 1 << 1,
            Neutral = 1 << 2
        }

        [SerializeField]
        private Teams hittableTeams;
        public bool multiHitCheck = true;
        public bool ignoreObstacle;
        public bool externalSetupAllowed = false;
        [ShowIf(nameof(externalSetupAllowed))]
        public TeamToLayerSetup teamsToLayer;

        private void Start() {
        }

        protected override void PreTriggerCheck(Collider2D other, out bool cancel) {
            if (string.IsNullOrEmpty(ObstacleTag)) {
                cancel = false;
            } else if (!ignoreObstacle && other.gameObject.CompareTag(ObstacleTag)) {
                cancel = true;
                BlockedByObstacle?.Invoke(other.gameObject);
                if(multiHitCheck)
                    enabled = false;
            } else if(other.gameObject.CompareTag(ClearTag)) {
                var hitter = other.GetComponent<Hitter>();
                if (hitter != null && !hitter.enabled) {
                    cancel = false;
                } else {
                    cancel = true;
                    Cleared?.Invoke(other.gameObject);
                    enabled = false;
                }
            }
            else {
                cancel = false;
            }
        }

        protected override void OnTriggered(Hittable hitObject) {
            Debug.Log($"Trying to hit {hitObject.name}", hitObject.gameObject);
            if ((hitObject.team & hittableTeams) == 0)
            {
                Debug.Log($"Hit Failed - team check {hitObject.team}");
                return;
            }

            if(multiHitCheck && hits.Contains(hitObject))
            {
                Debug.Log($"Hit Failed - Multi Hit check");
                return;
            }
            if(!enabled)
            {
                Debug.Log($"Hit Failed - I'm not enabled");
                return;
            }
            
            Debug.Log($"Hit successful");
            
            hits.Add(hitObject);
            
            hitObject.OnHitBy(this);
            HitSomething?.Invoke(hitObject);
        }
        public void SetTeams(Hitter.Teams teams) {
            if(!externalSetupAllowed)
                return;
            hittableTeams = teams;
            if(teamsToLayer != null)
                gameObject.layer = teamsToLayer.layersDict[teams];
        }
        public Vector2 GetDirection(Hittable targetHittable) {
            return Direction?? Vector2.zero;
        }

        private void OnDisable()
        {
            if(gameObject.activeInHierarchy)
                Debug.Log("Hitter Disabled");
        }
    }

}