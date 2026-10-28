using System;
using PointNSheep.BakuEngine.Combat.CombatStats;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using UnityEngine;

namespace PointNSheep.BakuEngine.Collectibles
{
	[RequireComponent(typeof(IDroppable))]
	public class DropMeOnDeath : MonoBehaviour
	{
		[Required]
		public Health target;
		private IDroppable _droppable;

		public void Start()
		{
			target.Died += OnTargetDied;
			_droppable = GetComponent<IDroppable>();
			_droppable.HideAsDroppableInside(target);
		}

		private void OnDestroy()
		{
			target.Died -= OnTargetDied;
		}

		private void OnTargetDied(Health health)
		{
			_droppable.Drop();
		}

		#region  Editor Helpers
		[Button]
		private void FindClosestAttachTarget()
		{
			RuntimeEditorUtils.FindClosest(this, transform.position, out target);
		}
		private void OnDrawGizmos()
		{
			if (target == null) return;
			
			Gizmos.color = Color.purple;
			Gizmos.DrawLine(transform.position, target.transform.position);
		}
		#endregion
	}
}