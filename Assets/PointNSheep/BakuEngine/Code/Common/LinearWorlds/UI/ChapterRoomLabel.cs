using PointNSheep.BakuEngine.GameStructure;
using PointNSheep.BakuEngine.GameStructure.Chapters;
using TMPro;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.LinearWorlds.UI
{
	public class ChapterRoomLabel : MonoBehaviour
	{
		public TextMeshProUGUI text;
		
		[Inject] private LinearWorldInfo _info;
		[Inject] private IChapterFlowManager _chapterFlowManager;
		[Inject] private ChapterRoomsDataProvider _roomsDataProvider;

		private void Start()
		{
			text.text = _roomsDataProvider.GetRoomCode(_info.ActiveRoom);
		}
	}
}