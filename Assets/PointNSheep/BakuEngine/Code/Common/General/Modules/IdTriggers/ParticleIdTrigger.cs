using System;
using UnityEngine;

namespace PointNSheep.BakuEngine.IdTriggers
{
    [RequireComponent(typeof(ParticleSystem))]
    public class ParticleIdTrigger : IdTriggerBase
    {
        public enum Action
        {
            Play,
            Stop
        }

        public Action action = Action.Play;

        private ParticleSystem ps;

        protected override void Awake()
        {
            base.Awake();
            ps = GetComponent<ParticleSystem>();
        }
        public override void OnFired()
        {
            switch (action)
            {
                case Action.Play:
                    ps.Play();
                    break;
                case Action.Stop:
                    ps.Stop();
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }


}