using System;
using UnityEngine;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using static UnityEngine.ParticleSystem;

namespace PointNSheep.BakuEngine.IdTriggers
{
	public class SpawnParticlesOnTrigger : BakuTriggerBase
	{
		public enum ParticleSpritesMode
		{
			None,
			Animated,
			Randomized
		}

		public ParticleSystem particlesPrefab;
		public ParticleSpritesMode spritesMode;
		[HideIf(nameof(spritesMode), ParticleSpritesMode.None)]
		public Sprite[] particleSprites;


		public bool inheritFlip = false;
		public bool inheritRotation = false;
		public Transform parent;
		public Transform followTarget;

		public Vector3 offset;


		protected override void OnTriggered()
		{
			var particleInstance = Instantiate(particlesPrefab, parent);
			particleInstance.transform.position = transform.position;
			if(inheritRotation)
				particleInstance.transform.rotation = transform.rotation;

			if (particleSprites != null && particleSprites.Length > 0 && spritesMode != ParticleSpritesMode.None)
			{
				ConfigureParticleSprite(particleInstance);
			}

			if (inheritFlip)
			{
				particleInstance.transform.localScale = Vector3.Scale(particleInstance.transform.localScale, transform.lossyScale.Signs());
			}

			if (followTarget != null)
			{
				var follow = particleInstance.gameObject.AddComponent<FollowTransform>();
				follow.target = followTarget;
				follow.offset = offset;
			}
		}

		private void ConfigureParticleSprite(ParticleSystem particleInstance)
		{
			var ts = particleInstance.textureSheetAnimation;
			

			while(ts.spriteCount > 0)
			{
				ts.RemoveSprite(0);
			}

			foreach (var t in particleSprites)
			{
				ts.AddSprite(t);
			}

			ts.enabled = true;
			switch (spritesMode)
			{
				case ParticleSpritesMode.Animated:
					ts.startFrame = new MinMaxCurve(0, 0);
					ts.frameOverTime = new MinMaxCurve(0, particleSprites.Length - 1f);
					ts.cycleCount = 1;
					break;
				case ParticleSpritesMode.Randomized:
					ts.startFrame = new MinMaxCurve(0, particleSprites.Length - 1f);
					ts.frameOverTime = new MinMaxCurve(1, 1);
					ts.cycleCount = 0;
					break;
				default:
					throw new ArgumentOutOfRangeException();
			}
		}

	}
}
