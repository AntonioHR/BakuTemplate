using System;
using FMODUnity;
using PointNSheep.BakuEngine.UI;
using UnityEngine;

namespace PointNSheep.BakuEngine.PointNSheep.Common.UI
{
	public class PopupSfx : MonoBehaviour
	{
		public EventReference closeSfx;
		
		private PopupView _popupView;
		private Camera _cam;

		private void Start()
		{
			_cam = Camera.main;
			_popupView = GetComponentInParent<PopupView>();
			_popupView.Closed += OnClosed;
		}

		private void OnDestroy()
		{
			_popupView.Closed -= OnClosed;
		}

		private void OnClosed(PopupCloseParameters obj)
		{
			if(obj.triggerEffects)
				RuntimeManager.PlayOneShot(closeSfx, _cam.transform.position);
		}
	}
}