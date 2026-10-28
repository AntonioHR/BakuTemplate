using System;
using System.Linq;
using PointNSheep.BakuEngine.Debugging;
using PointNSheep.BakuEngine.Utils;
using TypeChecker;
using UnityEngine;

namespace BakuEngine.Vfx
{
	[ExecuteInEditMode]
	public class SpriteFxComponent : MonoBehaviour
	{
		public SpriteFx.State state;
		public int lutColorCount = 32;
		[SerializeField] private SpriteRenderer[] extraSprites;
		private SpriteFx _fx;
		
		private PriorityEffectRunner<SpriteFxAnimation> _runner;
		private bool _initialized;

		private void Awake()
		{
			CheckInitialized();
		}


		private void OnValidate()
		{
			if(_fx == null && ! Application.isPlaying)
				InitFx();
		}

		private void CheckInitialized()
		{
			if(_initialized)
				return;
			
			if(_fx == null)
				InitFx();
			_runner = new SpriteFxPriorityAnimationRunner(_fx);
			_initialized = true;
		}
		private void InitFx()
		{
			// PnSDebugging.Log($"Initializing SpriteFxComponent:{gameObject.name}", category:"Sprite Fx", color: Color.cadetBlue);
			var srs = extraSprites.Append(GetComponent<SpriteRenderer>()).NotNull().ToList();
			_fx = new SpriteFx(srs, lutColorCount);
		}

		public RequestHandle RequestAnimation(SpriteFxAnimation spriteAnimation, int priority, bool interrupt)
		{
			CheckInitialized();
			return _runner.AddEffect(spriteAnimation, priority, interrupt);
		}
		
		private void LateUpdate()
		{
			_fx.SetState(state);
			
			if(_runner != null)
				_runner.Update();
			else
			{
				//For Debug Purposes
				_fx.SetState(state);
			}
		}


		public void AddRenderer(SpriteRenderer spriteRenderer)
		{
			CheckInitialized();
			_fx.AddRenderer(spriteRenderer);
		}

		public void RemoveRenderer(SpriteRenderer spriteRenderer)
		{
			CheckInitialized();
			_fx.RemoveRenderer(spriteRenderer);
		}
	}
}