using System;
using System.Linq;
using PointNSheep.BakuEngine.Combat.CombatStats;
using PointNSheep.BakuEngine.GameStructure.Chapters;
using PointNSheep.BakuEngine.GameStructure.Data;
using PointNSheep.BakuEngine.IdTriggers;
using PointNSheep.BakuEngine.Interactables;
using PointNSheep.BakuEngine.LinearWorlds;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.Collectibles
{
	[RequireComponent(typeof(IdTriggerContext))]
	public class CollectiblePickup : ObjectTrigger<ObjectCollector>, IDroppable
	{
		public event Action Collected;
		public bool WasCollected => _wasCollected;

		[ShowInInspector]
		public CollectibleSetAsset SetAsset => _setAsset;
		[Required, InfoBox("Must Add Item Id to set asset", TriMessageType.Warning, visibleIf:nameof(_CanAddItem))]
		public string itemId;

		public CollectibleVisuals visuals;
		[Inject]
		private CollectibleService _collectibleService;

		[Inject]
		private RoomPickupHandler _handler;
		private CollectibleSetAsset _setAsset;

		private Collider2D _collider;
		private bool _wasCollected;

		private void OnValidate()
		{
			if (!Application.isPlaying && _setAsset == null && gameObject.scene.name != null)
			{
				_setAsset = FindAnyObjectByType<RunFromRoomInfo>().Chapter?.ChapterDefinition?.CollectibleSetAsset;
			}
		}

		[Inject]
		private void Init(IChapterFlowManager flowManager)
		{
			_setAsset = flowManager.ActiveChapterDefinition.CollectibleSetAsset;
		}

		private void Start()
		{
			_collider = GetComponent<Collider2D>();
			visuals.SetPreCollected(CheckPreCollected());
			visuals.SetCollected(false);
		}
		

		public bool CheckPreCollected()
		{
			return _collectibleService.GetSetFor(_setAsset).IsCollected(itemId);
		}

		
		public void HideAsDroppableInside(Health target)
		{
			transform.position = target.transform.position;
			gameObject.SetActive(false);
			visuals.OnHiddenInside(target);
		}

		public void Drop()
		{
			gameObject.SetActive(true);
			visuals.OnDropped();
		}

		protected override void OnTriggered(ObjectCollector hitObject)
		{
			CollectByTouch();
		}

		private void CollectByTouch()
		{
			OnCollected();
			visuals.SetCollected(true);
			_collider.enabled = false;
		}

		public void CollectNoTouch()
		{
			OnCollected();
			gameObject.SetActive(false);
		}

		private void OnCollected()
		{
			_wasCollected = true;
			_handler.OnPickedUp(this);
			Collected?.Invoke();
		}

		#region Debugs
		[Button][ShowIf(nameof(_CanAddItem))]
		public void _AddItemToSet()
		{
			RuntimeEditorUtils.SafeSaveUndo(_setAsset, $"Added Item Id {itemId}");
			_setAsset.collectibles.Add(new CollectibleSetAsset.CollectibleDefinition(){id = itemId});
		}

		private bool _CanAddItem()
		{
			return !string.IsNullOrEmpty(itemId) && _setAsset != null && _setAsset.collectibles.All(i => i.id != itemId);
		}
		#endregion
	}
}