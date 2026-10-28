using System;
using PointNSheep.BakuEngine.Utils;

namespace PointNSheep.BakuEngine.BakuActions.StepBehaviours
{
	[Serializable]
	public class BakuToggleActivationStepBehaviour : IStepBehaviourPreset
	{
		public BakuToggleBase[] targets;
		public ToggleBehaviour beginBehaviour = ToggleBehaviour.Activate;
		public ToggleBehaviour completeBehaviour = ToggleBehaviour.Deactivate;

		public StepBehaviourInstanceBase BuildInstance() {
			return new Instance(this);
		}


		public class Instance : StepBehaviourInstanceBase<BakuToggleActivationStepBehaviour> {
			public override bool RequireContinue => false;
            
            
    
			public Instance(BakuToggleActivationStepBehaviour preset):base(preset)
			{
			}

			protected override void Init()
			{
				
			}

			public override void Begin()
			{
				preset.targets.RunBehaviourOnAll(preset.beginBehaviour);
			}

			public override void Complete()
			{
				preset.targets.RunBehaviourOnAll(preset.completeBehaviour);
			}
		}
	}
}