using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BakuEngine.Vfx
{
	public static class ParticleUtils
	{
		public static void SetTextureSheet(this ParticleSystem particleSystem, List<Sprite> sprites)
		{
			particleSystem.SetTextureSpriteCount(sprites.Count, sprites.FirstOrDefault());

			var anim = particleSystem.textureSheetAnimation;
			for (int i = 0; i < sprites.Count; i++)
			{
				anim.SetSprite(i, sprites[i]);
			}
		}
		public static void SetTextureSheet(this ParticleSystem particleSystem, Sprite[] sprites)
		{
			particleSystem.SetTextureSpriteCount(sprites.Length, sprites.FirstOrDefault());

			var anim = particleSystem.textureSheetAnimation;
			for (int i = 0; i < sprites.Length; i++)
			{
				anim.SetSprite(i, sprites[i]);
			}
		}

		public static void SetTextureSpriteCount(this ParticleSystem particleSystem, int target, Sprite nullSprite)
		{
			Debug.Assert(target >= 0);
			var anim = particleSystem.textureSheetAnimation;
			int startCount = anim.spriteCount;

			//over
			for (int i = startCount - target; i > 0; i--)
			{
				anim.RemoveSprite(0);
			}
			//under
			
			for (int i = target - startCount; i > 0; i--)
			{
				anim.AddSprite(nullSprite);
			}
		}
	}
}