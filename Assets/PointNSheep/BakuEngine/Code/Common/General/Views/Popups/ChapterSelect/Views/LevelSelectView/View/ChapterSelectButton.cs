using PointNSheep.BakuEngine.GameStructure.Chapters;
using PointNSheep.BakuEngine.UI;
using PointNSheep.BakuEngine.UI.ItemPanel;
using PointNSheep.BakuEngine.UI.SelectionGroup;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using UnityEngine;
using UnityEngine.Localization.Components;
using UnityEngine.UI;
using Zenject;

namespace PointNSheep.BakuEngine.Views.ChapterSelect.LevelSelectView
{
	[DeclareBoxGroup("Components")]
	[DeclareBoxGroup("Assets")]
	[DeclareBoxGroup("Toggles")]
	[RequireComponent(typeof(Button))]
	public class ChapterSelectButton : MonoBehaviour, IPanelElement<ChapterData>, ISelectionElement
	{
		[GroupNext("Components")]
		[SerializeField] private Image icon;
		[SerializeField] private LocalizeStringEvent titleLabelEvent;
		[GroupNext("Assets")] 
		[SerializeField] private Sprite iconCompleted;
		[SerializeField] private Sprite iconCurrent;
		[SerializeField] private Sprite iconLocked;
		[GroupNext("Toggles")]
		[SerializeReference] public IToggle[] isUnlockedToggles;
		[SerializeReference] public IToggle[] isSelectedToggles;
		

		private Button _button;
		private SelectionGroup _selectionGroup;
		private ChapterData _data;
		public ChapterData Data => _data;


		private void Awake()
		{
			_button = GetComponent<Button>();
			_selectionGroup = GetComponentInParent<SelectionGroup>();
			Debug.Assert(_selectionGroup != null, nameof(_selectionGroup) + " != null");
			_button.onClick.AddListener(Select);
			_selectionGroup.SelectionChanged += RefreshSelected;
		}
		public void Refresh(ChapterData data)
		{
			Debug.Assert(_button != null, nameof(_button) + " != null");
			_data = data;
			titleLabelEvent.StringReference = data.ChapterDefinition.HeaderInfo.Title;
			_button.enabled = data.Unlocked;
			isUnlockedToggles.SetAllTo(data.Unlocked);
			icon.sprite = GetIconSprite();
		}

		private Sprite GetIconSprite()
		{
			if(!_data.Unlocked)
				return iconLocked;
			
			if(_data.Completed)
				return  iconCompleted;
			
			return  iconCurrent;
		}

		private void RefreshSelected(ISelectionElement selection)
		{
			isSelectedToggles.SetAllTo((selection as ChapterSelectButton) == this);
		}

		public void Select()
		{
			_selectionGroup.OnItemSelected(this);
		}
	}
}
