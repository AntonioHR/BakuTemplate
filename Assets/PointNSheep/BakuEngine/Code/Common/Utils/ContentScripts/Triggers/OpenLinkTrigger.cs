using System.Threading.Tasks;
using PointNSheep.BakuEngine.UI;
using TriInspector;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.Utils
{
	public class OpenLinkTrigger : BakuTriggerBase
	{
		[Inject]
		private PopupSpawnService _popupSpawnService;
		[Inject]
		private DiContainer _container;
		
		public bool requireConfirmation;
		[ShowIf(nameof(requireConfirmation))]
		public LocalizedConfirmationTextPreset confirmationText;
		public string link;

		protected override void OnTriggered()
		{
			if(!requireConfirmation)
				OpenLink();
			else
			{
				BeginConfirmationCheck().FireAndForget();
			}
		}

		private async Task BeginConfirmationCheck()
		{
			var popup =_popupSpawnService.SpawnPopupView<GenericConfirmationPopupViewController, GenericConfirmationPopupView>(_container);
			var confirmed = await popup.ShowAsync(confirmationText);
			
			if(confirmed)
				OpenLink();
		}

		private void OpenLink()
		{
			Application.OpenURL(link);
		}
	}
}