using System;
using PointNSheep.BakuEngine.GameStructure.Chapters;
using PointNSheep.BakuEngine.GameStructure.Data;
using PointNSheep.BakuEngine.Utils;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UI;

namespace PointNSheep.BakuEngine.Views.ChapterSelect.LevelSelectView
{
	public class RoomPanel : MonoBehaviour
	{
		public event Action<RoomData> Refreshed;
		[SerializeReference] private IToggle[] emptyRoomToggles;
		[SerializeField] private Image roomPreview;
		[SerializeField] private TMP_Text roomTitleLabel;
		[SerializeField] private Button playButton;
		
		public RoomData RoomData { get; private set; }

		public Button PlayButton => playButton;

		public void Refresh(RoomData room)
		{
			emptyRoomToggles.SetAllTo(room == null);
			
			if (room == null)
			{
				roomPreview.gameObject.SetActive(false);
				playButton.interactable = false;
				return;
			}
			roomPreview.gameObject.SetActive(true);
			roomTitleLabel.text = room.RoomDef.Title.IsEmpty ? "[TITLE MISSING]" : room.RoomDef.Title.GetLocalizedString();
			roomPreview.sprite = room.RoomDef.PreviewSprite;
			playButton.interactable = true;
			RoomData =  room;
			Refreshed?.Invoke(room);
		}
	}
}
