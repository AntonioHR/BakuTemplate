using System;
using DG.Tweening;
using TriInspector;
using UnityEngine;
using Random = UnityEngine.Random;

namespace PointNSheep.BakuEngine.Utils
{
	[DeclareFoldoutGroup("Tween")]
	public abstract class TweenLoopBase : MonoBehaviour
	{
		[GroupNext("Tween")]
		public bool stopOnDisable = true;
		public bool restartOnReenable = true;
		public bool nonScaledTime = false;
		public bool addRandomDelay = false;
		public Ease easeFunction = Ease.InOutCirc;
		private Tween _tween;
		// Start is called before the first frame update
		void Start()
		{
			Restart();
		}
		public void Restart()
		{
			Stop();
			_tween = BuildTween();
			ConfigureTween();
		}

		protected abstract Tween BuildTween();

		private void ConfigureTween()
		{
			if (addRandomDelay)
				_tween.SetDelay(Random.Range(0, 1));
			_tween.SetEase(easeFunction);
			_tween.SetLoops(-1, LoopType.Yoyo);
			if (nonScaledTime)
				_tween.SetUpdate(UpdateType.Normal, true);
		}

		private void OnEnable()
		{
			if(restartOnReenable)
			{
				Restart();
			}
		}

		private void OnDisable()
		{
			if (stopOnDisable)
			{
				Stop();
			}
		}

		public void Stop()
		{
			if (_tween != null)
			{
				_tween.Restart();
				_tween.Kill();
				_tween = null;
			}
		}
	}
}