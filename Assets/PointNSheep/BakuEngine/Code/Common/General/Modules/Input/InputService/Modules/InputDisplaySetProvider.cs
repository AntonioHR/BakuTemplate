using PointNSheep.BakuEngine.Utils;
using Zenject;

namespace PointNSheep.BakuEngine.Input
{
	public class InputDisplaySetProvider : IInputDisplaySetProvider
	{
		private readonly IControlSchemeSource _controlSchemeSource;
		public GenericDictionary<ControlSchemeId, InputActionsDisplaySetBase> DisplaySets;

		public InputDisplaySetProvider(IControlSchemeSource controlSchemeSource)
		{
			_controlSchemeSource = controlSchemeSource;
		}
		
		[Inject]
		private void Config(InputServiceConfigs configs)
		{
			this.DisplaySets = configs.displaySets;
		}

		public InputActionsDisplaySetBase ActiveInputDisplaySet => GetInputDisplaySet(_controlSchemeSource.ActiveControlScheme);

		public InputActionsDisplaySetBase GetInputDisplaySet(ControlSchemeId controlSchemeId) => DisplaySets[controlSchemeId];
	}
}