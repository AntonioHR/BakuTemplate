using System;
using System.Linq;
using PointNSheep.BakuEngine.GameStructure.Chapters;
using PointNSheep.BakuEngine.UI.ItemPanel;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace PointNSheep.BakuEngine.Collectibles.UI
{
	public class ChapterCollectiblePanel : MonoBehaviour
	{
		public Transform container;
		public ChapterCollectiblePanelElement elementPrefab;
		[Inject]
		private IChapterFlowManager _chapterFlowManager;
		[Inject]
		private CollectibleService _service;

		[Inject] private IInstantiator _instantiator;

		private ICollectibleSet _collectibleSet;
		private ItemPanel<ChapterCollectiblePanelElement, CollectibleItem> _panel;

		private void Start()
		{
			_collectibleSet = _service.GetSetFor(_chapterFlowManager.ActiveChapterDefinition.CollectibleSetAsset);
			_panel = new ItemPanel<ChapterCollectiblePanelElement, CollectibleItem>(elementPrefab, container,
				_instantiator, ItemPanelSpawnBehaviour.ClearPreSpawned);
			Refresh();
		}

		public void Refresh()
		{
			_panel.Refresh(_collectibleSet.Collectibles);
		}

		public void OnPickup(string itemId)
		{
			_panel.Refresh(_collectibleSet.Collectibles);
			var item = _collectibleSet.GetItem(itemId);
			var newItem = _panel.Items.First(i => i.Item == item);
			newItem.AnimateCollected();
		}
	}
}