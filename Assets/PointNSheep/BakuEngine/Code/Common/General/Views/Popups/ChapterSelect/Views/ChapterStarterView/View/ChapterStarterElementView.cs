using PointNSheep.BakuEngine.GameStructure.Chapters;
using UnityEngine;
using UnityEngine.Localization.Components;
using UnityEngine.UI;
using Zenject;

namespace PointNSheep.BakuEngine.Views.ChapterSelect.ChapterStarterView
{
	public class ChapterStarterElementView : MonoBehaviour
	{
		[Inject]
		private SignalBus _signalBus;
		
		public Button button;
		public LocalizeStringEvent titleLabelEvent;
		public Image icon;
		private ChapterData _viewModel;
		private IChapterDefinition ChapterDefinition => _viewModel.ChapterDefinition;

		private void Awake()
		{
			button.onClick.AddListener(OnButtonClick);
		}
		public void Setup(ChapterData viewModel)
		{
			this._viewModel = viewModel;
			titleLabelEvent.StringReference = ChapterDefinition.HeaderInfo.Title;
			icon.sprite = ChapterDefinition.HeaderInfo.Icon;
			icon.color = ChapterDefinition.HeaderInfo.Color;
		}
		

		private void OnButtonClick()
		{
			_signalBus.Fire(new StartChapterRequestedSignal(ChapterDefinition));
		}

	}
}