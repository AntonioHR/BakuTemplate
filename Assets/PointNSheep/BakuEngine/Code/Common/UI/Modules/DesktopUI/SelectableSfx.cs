using System;
using FMODUnity;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PointNSheep.BakuEngine.UI.DesktopUI
{
	[DeclareBoxGroup("Selectable")]
	public class SelectableSfx : MonoBehaviour, ISelectHandler, IPointerEnterHandler
	{
		[Group("Selectable")]
		public EventReference selectSfx;
		public EventReference hoverSfx;

		private Camera _cam;
		private Selectable _sel;

		private void Awake()
		{
			_cam = Camera.main;
			_sel = GetComponent<Selectable>();
			OnAwake();
		}

		protected virtual void OnAwake()
		{
		}


		void ISelectHandler.OnSelect(BaseEventData eventData)
		{
			PlaySfx(selectSfx);
		}

		protected void PlaySfx(EventReference sfx)
		{
			RuntimeManager.PlayOneShot(sfx, _cam.transform.position);
		}

		void IPointerEnterHandler.OnPointerEnter(PointerEventData eventData)
		{
			if(_sel == null || (_sel.interactable && _sel.enabled) && this.enabled)
				PlaySfx(hoverSfx);
		}
	}
}