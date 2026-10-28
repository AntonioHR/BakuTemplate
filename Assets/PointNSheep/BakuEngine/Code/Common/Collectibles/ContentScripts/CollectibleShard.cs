using System;
using PointNSheep.BakuEngine.Combat.CombatStats;
using PointNSheep.BakuEngine.Interactables;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using UnityEngine;

namespace PointNSheep.BakuEngine.Collectibles
{
	[RequireComponent(typeof(CollectibleVisuals))]
	public class CollectibleShard : ObjectTrigger<ObjectCollector>, IDroppable
	{
		public event Action Collected;
		
		[Required]
		public CollectibleShardRequirement target;
		private CollectibleVisuals _visuals;
		private Collider2D _collider;
		private bool _registered;

		private void Awake()
		{
			_collider = GetComponent<Collider2D>();
			_visuals = GetComponent<CollectibleVisuals>();
		}

		private void Start()
		{
			EnsureRegistered();
			_visuals.SetPreCollected(target.pickup.CheckPreCollected());
			_visuals.SetCollected(false);
		}

		private void EnsureRegistered()
		{
			if (_registered) return;
			_registered = true;
			target.Register(this);
		}

		protected override void OnTriggered(ObjectCollector hitObject)
		{
			_collider.enabled = false;
			_visuals.SetCollected(true);
			target.OnShardCollected();
			Collected?.Invoke();
		}
		public void HideAsDroppableInside(Health dropTarget)
		{
			EnsureRegistered();
			gameObject.SetActive(false);
			transform.position = dropTarget.transform.position;
			_visuals.OnHiddenInside(dropTarget);
		}

		public void Drop()
		{
			gameObject.SetActive(true);
			_visuals.OnDropped();
		}


		private void OnDrawGizmos()
		{
			if (target != null)
			{
				Gizmos.color = Color.yellowNice;
				
				Gizmos.DrawLine(transform.position, target.transform.position);
			}
		}

		[Button]
		private void FindClosestPickup()
		{
			RuntimeEditorUtils.FindClosest(this, transform.position, out target);
		}
	}
}