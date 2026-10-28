using System;
using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using UnityEngine;

namespace BakuEngine.Vfx
{
	public class SpriteFx 
	{
		public const int EffectCount = 4;
		private readonly float _colorStep;
		public enum EffectIndex {None, Replace, Screen, Unused1, Unused2}
		
		
		private readonly int _lutColorCount;
		private readonly List<SpriteRenderer> _sprites;

		public SpriteFx(List<SpriteRenderer> sprites, int lutColorCount = 32)
		{
			_sprites = sprites;
			_lutColorCount = lutColorCount;
			_colorStep = 1.0f / lutColorCount;
		}

		public void AddRenderer(SpriteRenderer spriteRenderer)
		{
			_sprites.Add(spriteRenderer);
		}

		public void RemoveRenderer(SpriteRenderer spriteRenderer)
		{
			spriteRenderer.color = State.Default.ToColor(_colorStep).WithAlpha(spriteRenderer.color.a);
			_sprites.Remove(spriteRenderer);
		}

		public void Reset()
		{
			SetState(State.Default);
		}

		public void SetState(State state)
		{
			foreach (var sr in _sprites)
			{
				sr.color = state.ToColor(_colorStep).WithAlpha(sr.color.a);
			}
		}

		[Serializable]
		public struct State
		{
			[Range(0, 31)]
			public int colorIndex;
			[Range(0, 1)]
			public float lerp;
			public EffectIndex effectIndex;
			public static State Default => new State()
			{
				colorIndex =  0,
				lerp = 0,
				effectIndex = EffectIndex.None
			};

			public Color ToColor(float colorStep)
			{
				var colorCoordinate = colorIndex * colorStep;
				var effectIndex0To1 = (float)effectIndex / EffectCount;
				return new Color(colorCoordinate, 1 - lerp,
					effectIndex0To1, 1);
			}
		}
	}

	[Serializable]
	public class SpriteFxAnimation
	{
		public SpriteFx.State target;
		public float timeToTarget;
		public float timeAtTarget;
		public float timeFromTarget;
		public float loopInterval;
		public bool loopForever;
		[HideIf(nameof(loopForever))]
		public int loops = 1;

		public float LoopAnimationDuration => timeToTarget + timeAtTarget + timeFromTarget;
		public float LoopTotalDuration => LoopAnimationDuration + loopInterval;
		public float ExecutionDuration => loopForever? float.PositiveInfinity : LoopTotalDuration * loops - loopInterval;
		
		public SpriteFx.State GetState(float elapsedSeconds)
		{
			return new SpriteFx.State()
			{
				colorIndex = target.colorIndex,
				lerp = Mathf.Lerp(0, target.lerp, GetT(elapsedSeconds)),
				effectIndex = target.effectIndex
			};
		}
		private float GetT(float elapsedSeconds)
		{
			float t = elapsedSeconds % LoopTotalDuration;

			if (t < timeToTarget)
				return t / timeToTarget;
			t -= timeToTarget;
			if (t < timeAtTarget)
				return 1;
			t -= timeAtTarget;
			if (t < timeFromTarget)
				return (1 - t / timeFromTarget);
			
			return 0;
		}
	}
}