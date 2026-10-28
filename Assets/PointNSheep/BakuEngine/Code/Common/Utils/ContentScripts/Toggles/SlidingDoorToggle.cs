using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using TriInspector;
using UnityEngine;

namespace PointNSheep.BakuEngine.Utils
{
	public class SlidingDoorToggle : BakuToggleBase
	{
		public enum PresetId
		{
			Orange,
			Green,
			Gold,
			Glass
		}

		[OnValueChanged(nameof(RefreshPreset))]
		public PresetId presetId;
		public List<Preset> allPresets;
		public Ease easing = Ease.Linear;
		public Vector3 offset;
		public float moveSpeed = 4;
		public Collider2D[] disableOnMove;
		private Vector3 _baseLocalPos;
		private TweenerCore<Vector3, Vector3, VectorOptions> _tween;
		private Preset _preset;
		private SpriteRenderer _spriteRenderer;

		protected override void Init(bool state)
		{
			_baseLocalPos = transform.localPosition;
			_spriteRenderer = GetComponent<SpriteRenderer>();
			RefreshPreset();
			SetStateInstantly(state);
		}
		
		protected override void Refresh(bool value)
		{
			if(_tween!= null && _tween.IsActive())
				_tween.Kill();

			foreach (var col in disableOnMove)
			{
				col.enabled = !value;
			}
			_spriteRenderer.sprite = value ? _preset.spriteOpen : _preset.spriteClosed;
			_tween = transform.DOLocalMove(TargetPos(value), moveSpeed).SetSpeedBased().SetEase(easing);
		}

		private void SetStateInstantly(bool value)
		{
			foreach (var col in disableOnMove)
			{
				col.enabled = !value;
			}
			_spriteRenderer.sprite = value ? _preset.spriteOpen : _preset.spriteClosed;
			transform.localPosition = TargetPos(value);
			
		}

		private Vector3 TargetPos(bool value)
		{
			if(value)
				return _baseLocalPos + offset;
			else
				return _baseLocalPos;
		}

		private void OnDrawGizmos()
		{
			if (!Application.isPlaying)
			{
				Gizmos.color = Color.red;
				Gizmos.DrawLine(transform.position, transform.position + offset);
			}
		}

		private void RefreshPreset()
		{
			_preset = allPresets.First(p=>p.id == presetId);
			if (!Application.isPlaying)
			{
				RuntimeEditorUtils.SafeSaveUndo(this, "Preset changed");
				GetComponent<SpriteRenderer>().sprite = _preset.spriteClosed;
			}
		}
		[Serializable]
		public class Preset
		{
			public PresetId id;
			public Sprite spriteClosed;
			public Sprite spriteOpen;
		}
	}
}