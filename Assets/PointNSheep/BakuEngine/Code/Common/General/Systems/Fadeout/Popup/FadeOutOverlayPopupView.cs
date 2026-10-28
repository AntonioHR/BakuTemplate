using System;
using DG.Tweening;
using PointNSheep.BakuEngine.UI;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using UnityEngine.UI;

namespace PointNSheep.BakuEngine.Fadeout
{
	public class FadeOutOverlayPopupView : PopupView
	{
		public Image img;
		public float hideTime = .5f;
		public float showTime = .5f;
		public Ease showEasing = Ease.Linear;
		public Ease hideEasing = Ease.Linear;
		protected override void Start()
		{
			base.Start();
			FadeOutInstantly();
		}

		public void FadeIn(Action onShown, float? durationOverride = null)
		{
			Debug.Assert(durationOverride != 0);
			SetRaycast(true);
			var tween = img.DOColor(img.color.WithAlpha(1), durationOverride ?? showTime).SetEase(showEasing).OnComplete(onShown.Invoke);
		}

		public void FadeInInstantly()
		{
			SetRaycast(true);
			img.color = img.color.WithAlpha(1);
		}
		public void FadeOut(Action onHidden, float? durationOverride = null)
		{
			Debug.Assert(durationOverride != 0);
			SetRaycast(false);
			var tween = img.DOColor(img.color.WithAlpha(0), durationOverride ?? hideTime).SetEase(hideEasing).OnComplete(onHidden.Invoke);
		}
		public void FadeOutInstantly()
		{
			SetRaycast(false);
			img.color = img.color.WithAlpha(0);
		}

		private void SetRaycast(bool value)
		{
			img.raycastTarget = value;
		}
	}
}