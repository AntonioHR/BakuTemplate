using System;
using System.Linq;
using PointNSheep.BakuEngine.Core.Persistence.Data.HeaderData;
using PointNSheep.BakuEngine.Core.Persistence.Data.SaveSlots;
using UnityEngine;
using UnityEngine.UI;

namespace PointNSheep.BakuEngine.Views
{
	public class SaveSlotProfileIcon : MonoBehaviour
	{
		[Serializable]
		public class IconOption
		{
			public int requiredCompletedChapter;
			public Sprite icon;
		}
		public IconOption[] options;
		public Image icon;

		public void Refresh(ISaveSlotInfo saveSlot)
		{
			icon.gameObject.SetActive(!saveSlot.IsEmptySlot);
			if (!saveSlot.IsEmptySlot)
			{
				var completedChapter =
					saveSlot.GetHeaderInfoModule<ChaptersProgressInfoModule>()?.maxCompletedChapter ?? -1;

				var option = options.Last(o => o.requiredCompletedChapter <= completedChapter);
				icon.sprite = option.icon;
			}
		}
		
	}
}