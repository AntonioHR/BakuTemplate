using PointNSheep.BakuEngine.CharacterControls.Core;

namespace PointNSheep.BakuEngine.CharacterControls
{
    public class ReleaseChargeTriggerNode: ActionTriggerNodeBase
    {
        public string input;
        public float requirement = 1;

        public override IActionTrigger BuildTrigger()
        {
            return new Trigger(this);
        }

        public class Trigger : ActionTriggerBase<ReleaseChargeEvent>
        {
            private ReleaseChargeTriggerNode owner;

            public Trigger(ReleaseChargeTriggerNode owner)
            {
                this.owner = owner;
            }

            protected override bool Check(ActionContext context, ReleaseChargeEvent t)
            {
                return t.input == owner.input && t.charge >= owner.requirement;
            }

            protected override void OnTriggered(ActionContext context, ReleaseChargeEvent @event)
            {
            }
        }
    }
}