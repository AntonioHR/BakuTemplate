using System;
using PointNSheep.BakuEngine.ComponentToggles;
using PointNSheep.BakuEngine.Debugging;
using Zenject;

namespace PointNSheep.BakuEngine.CharacterControls.IPlayer
{
	public class PlayerCapabilitiesBinder
	{
		private readonly IPlayerComponents _components;
		private readonly IPlayerCapabilities _capabilities;

		public PlayerCapabilitiesBinder(IPlayerComponents components, IPlayerCapabilities capabilities)
		{
			_components = components;
			_capabilities = capabilities;
		}

		[Inject]
		private void Init()
		{	
			//Add Standard Bindings
			if (_components.ComboActionsControl != null) 
				_capabilities.ActionsControl.Bind(_components.ComboActionsControl);
			foreach (var actionBehaviour in _components.ActionBehaviours)
			{
				_capabilities.ActionsControl.Bind(actionBehaviour);
			}
			if(_components.Mover != null)
				_capabilities.MovementControl.Bind(_components.Mover.SetFreeMoveEnabled);
			
			PnSDebugging.Log($"Bound Player Capabilities", _components.Mover?.gameObject);
		}
	}
}