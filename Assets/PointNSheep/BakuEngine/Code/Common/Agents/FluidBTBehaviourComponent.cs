using System;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.Agents {
    public abstract class FluidBTBehaviourComponent : FluidBTBehaviourComponentBase
    {
        public int priority;
        [SerializeReference]
        public IConditionCheck condition;
        public override int Priority => priority;

        protected override IConditionCheck GetCondition()
        {
            return condition;
        }
    }
}
