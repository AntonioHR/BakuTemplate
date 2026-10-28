using PointNSheep.BakuEngine.GameStructure.Chapters;
using PointNSheep.BakuEngine.GameStructure.Data;
using PointNSheep.BakuEngine.UI;
using PointNSheep.BakuEngine.UI.DesktopUI;
using PointNSheep.BakuEngine.UI.ItemPanel;
using PointNSheep.BakuEngine.UI.SelectionGroup;
using PointNSheep.BakuEngine.Utils;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace PointNSheep.BakuEngine.Views.ChapterSelect.LevelSelectView
{
	[RequireComponent(typeof(DesktopButton))]
	public class RoomSelectButton : MonoBehaviour, IPanelElement<RoomData>, ISelectionElement
	{
		[SerializeField] private Image topIcon;
		[SerializeField] private Image middleIcon;
		[SerializeField] private Image collectibleIcon;
		[SerializeField] private TMP_Text roomNameLabel;
		[SerializeReference] private IToggle[] isSelectedToggles;
		[SerializeReference] private IToggle[] isUnlockedToggles;
		[SerializeReference] private IToggle[] isCompletedToggles;
		
		[SerializeField] private Sprite startIconSprite;
		[SerializeField] private Sprite lockedIconSprite;
		[SerializeField] private Sprite challengeIconSprite;
		[SerializeField] private Sprite collectibleIconCollected;
		[SerializeField] private Sprite collectibleIconMissing;

		[Inject]
		private SignalBus _signalBus;
		private DesktopButton _button;
		private SelectionGroup _selectionGroup;
		private RoomData _data;
		public RoomData Data => _data;


		private void Awake()
		{
			_button = GetComponent<DesktopButton>();
			_selectionGroup = GetComponentInParent<SelectionGroup>();
			_button.onClick.AddListener(OnClick);
			_button.State.AddListener(ButtonStateChanged);
		}

		private void OnClick()
		{
			_signalBus.Fire<RoomSelectionSubmitSignal>();
		}

		private void ButtonStateChanged(ButtonState obj)
		{
			if(obj == ButtonState.Selected)
				Select();
		}

		private void Select()
		{
			_selectionGroup.OnItemSelected(this);
		}

		public void Refresh(RoomData data)
		{
			_data = data;
			roomNameLabel.text = data.RoomIndexString; 
			_button.enabled = data.IsVisited;
			isUnlockedToggles.SetAllTo(data.IsVisited);
			
			isCompletedToggles.SetAllTo(data.IsCompleted);

			CheckIconDisplay(data);
			RefreshCollectibleIcon(data);
		}

		private void RefreshCollectibleIcon(RoomData data)
		{
			collectibleIcon.gameObject.SetActive(data.CollectibleState != null);

			if (data.CollectibleState != null)
			{
				collectibleIcon.sprite = data.CollectibleState == true? collectibleIconCollected : collectibleIconMissing;
			}
		}

		private void CheckIconDisplay(RoomData data)
		{
			bool showTopIcon = false;
			bool showMiddleIcon = false;
			if (data.IsLocked)
			{
				showMiddleIcon = true;
				middleIcon.sprite = lockedIconSprite;

			} else if (data.IsDetour)
			{
				showTopIcon = true;
				topIcon.sprite = challengeIconSprite;
			}
			else if (data.DisplayIndex == 0)
			{
				showMiddleIcon = true;
				middleIcon.sprite = startIconSprite;
			}
			
			topIcon.gameObject.SetActive(showTopIcon);
			middleIcon.gameObject.SetActive(showMiddleIcon);
			bool anyIcon = showTopIcon || showMiddleIcon;
			roomNameLabel.gameObject.SetActive(!anyIcon);
		}

		public void OnSpawned()
		{
			_selectionGroup.SelectionChanged += RefreshSelected;
		}

		private void OnDestroy()
		{
			if(_selectionGroup != null)
				_selectionGroup.SelectionChanged -= RefreshSelected;
		}

		private void RefreshSelected(ISelectionElement selection)
		{
			isSelectedToggles.SetAllTo((selection as RoomSelectButton) == this);
		}
	}
}
