using PointNSheep.BakuEngine.Combat.CombatStats;
using PointNSheep.BakuEngine.IdTriggers;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using UnityEngine;

namespace PointNSheep.BakuEngine.Collectibles
{
	[RequireComponent(typeof(IdTriggerContext))]
	public class CollectibleVisuals : MonoBehaviour
	{
		[SerializeReference]
		public IToggle[] preCollectedToggles;
		[SerializeReference]
		public IToggle[] collectToggles;

		public GameObject hiddenInsideParticlesPrefab;

		private ICollectibleSet _set;
		private IdTriggerContext _idTriggerContext;
		private SpriteRenderer _spriteRenderer;

		private void Awake()
		{
			_idTriggerContext = GetComponent<IdTriggerContext>();
			_spriteRenderer = GetComponentInChildren<SpriteRenderer>();
		}

		public void SetPreCollected(bool value)
		{
			preCollectedToggles.SetAllTo(value);
		}
		public void SetCollected(bool value)
		{
			if (value)
			{
				_idTriggerContext.FireTrigger("collected");
				_spriteRenderer.enabled = false;
			}
			collectToggles.SetAllTo(value);
		}

		public void OnDropped()
		{
			_idTriggerContext.FireTrigger("dropped");
		}

		public void OnHiddenInside(Health target)
		{
			var instance = Instantiate(hiddenInsideParticlesPrefab, target.transform);
			
			var sr = target.GetComponent<SpriteRenderer>();
			foreach (var ps in instance.GetComponentsInChildren<ParticleSystem>())
			{
				target.OnDead.AddListener(ps.Stop);
				if (sr != null)
				{
					var shape = ps.shape;
					shape.shapeType = ParticleSystemShapeType.SpriteRenderer;
					shape.spriteRenderer = sr;
					shape.meshShapeType = ParticleSystemMeshShapeType.Edge;
				}
			}
		}
	}
}