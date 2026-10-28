using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using UnityEngine.Events;

namespace PointNSheep.BakuEngine.Combat.CombatStats
{
    public class HealthTriggers : ScriptFor<Health>
    {
        public UnityEvent OnDead;
        public UnityEvent OnHealed;
        public UnityEvent OnTookDamage;
        public UnityEvent OnTookDamageNonlethal;
        private bool initialized;
        private bool listening;

        private void OnEnable()
        {
            if(initialized)
            {
                StartListening();
            }
        }

        private void OnDisable()
        {
            StopListening();
        }


        protected override void OnInit()
        {
            initialized = true;
            StartListening();
        }
        

        private void StartListening()
        {
            Debug.Assert(initialized);
            Debug.Assert(!listening);
            listening = true;
            Target.OnDead.AddListener(OnDead.Invoke);
            Target.OnTookDamage.AddListener(OnTookDamage.Invoke);
            Target.OnHealed.AddListener(OnHealed.Invoke);
            Target.OnTookDamageNonlethal.AddListener(OnTookDamageNonlethal.Invoke);
        }
        private void StopListening()
        {
            listening = false;
            if (Target != null)
            {
                Target.OnDead.RemoveListener(OnDead.Invoke);
                Target.OnTookDamage.RemoveListener(OnTookDamage.Invoke);
                Target.OnHealed.AddListener(OnHealed.Invoke);
                Target.OnTookDamageNonlethal.RemoveListener(OnTookDamageNonlethal.Invoke);
            }
        }
    }
}