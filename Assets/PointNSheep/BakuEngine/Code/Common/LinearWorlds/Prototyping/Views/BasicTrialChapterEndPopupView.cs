using PointNSheep.BakuEngine.GameStructure.Chapters;
using PointNSheep.BakuEngine.UI;
using TMPro;
using UnityEngine.Localization;

namespace PointNSheep.BakuEngine.LinearWorlds
{
	public class BasicTrialChapterEndPopupView : PopupView
	{
		public LocalizedString completeMessage;

		public TextMeshProUGUI chapterText;

		public void Show(IChapterDefinition parametersChapterDefinition)
		{
			// chapterText.text = $"Chapter {parametersChapterDefinition.HeaderInfo.Title} Complete!";
			var chapterTitle = parametersChapterDefinition.HeaderInfo.Title.GetLocalizedString();
			chapterText.text = completeMessage.GetLocalizedString(chapterTitle);
		}
	}
}