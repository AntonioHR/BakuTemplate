using PointNSheep.BakuEngine.ComponentToggles;
using PointNSheep.BakuEngine.Core;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.Debugging
{
	[ProjectService]
	public class DebugService : BakuService
	{
		private readonly GatedBool _showDebugControlsGate = new GatedBool();
		public bool ShowDebugControls => _showDebugControlsGate.Value;
		public bool IsDebugEnabled { get; private set; }

		[Inject]
		private void Init()
		{
			IsDebugEnabled = Application.isEditor || Debug.isDebugBuild;
			_showDebugControlsGate.BaseValue = IsDebugEnabled;
		}
		
		public GateHandle BlockDisplayControls() => _showDebugControlsGate.BlockGate.AcquireBlock();
	}
}