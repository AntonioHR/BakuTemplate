using System;
using PointNSheep.BakuEngine.Core.Persistence.Data.HeaderData;
using PointNSheep.BakuEngine.Core.Persistence.Data.SaveSlots;
using PointNSheep.BakuEngine.Debugging;
using PointNSheep.BakuEngine.GameStructure.Chapters;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Tables;
using Zenject;

namespace PointNSheep.BakuEngine.Views
{
	[RequireComponent(typeof(LocalizeStringEvent))]
	public class SaveSlotElChapterLabel : MonoBehaviour
	{
		public LocalizedString emptyRef;
		private SaveSlotElement _el;
		private LocalizeStringEvent _ev;
		[Inject]
		private ProjectChaptersInfoService _infoService;

		private void Start()
		{
			_el = GetComponentInParent<SaveSlotElement>();
			_ev = GetComponent<LocalizeStringEvent>();
			_el.Refreshed += Setup;
			Setup();
		}

		private void OnDestroy()
		{
			_el.Refreshed -= Setup;
		}

		private void Setup()
		{
			if (_el.SaveSlotInfo.IsEmptySlot)
			{
				Hide();
				return;
			}
			
			var module = _el.SaveSlotInfo.GetHeaderInfoModule<ChaptersProgressInfoModule>();
			if (module == null)
			{
				PnSDebugging.LogError($"{nameof(ChaptersProgressInfoModule)} module is missing. Deactivating", category:"UI");
				Hide();
				return;
			}

			var chapter = _infoService.GetNextChapter(module.maxCompletedChapter);

			PnSDebugging.Log($"Setting entry to name for chapter {chapter.Id}");
			_ev.StringReference = chapter.HeaderInfo.Title;
		}

		private void Hide()
		{
			_ev.StringReference = emptyRef;
		}
	}
}