using UnityEngine;

namespace PointNSheep.BakuEngine.BakuVars
{
    public class OnConditionToggleParticles : ConditionListenerBase
    {
        public ParticleSystem targetOverride;
        private ParticleSystem target;

        protected override void OnStart()
        {
            target = targetOverride != null ? targetOverride : GetComponent<ParticleSystem>();
            base.OnStart();
        }

        protected override void OnIsDown(bool isFirstTime = false)
        {
            target.Stop();
        }

        protected override void OnIsUp(bool isFirstTime = false)
        {
            target.Play();
        }

    }
}