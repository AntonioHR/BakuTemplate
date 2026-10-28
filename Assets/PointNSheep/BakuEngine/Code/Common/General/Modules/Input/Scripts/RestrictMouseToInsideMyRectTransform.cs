using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using UnityEngine.InputSystem;
using Debug = UnityEngine.Debug;

namespace PointNSheep.BakuEngine.Input
{
	public class RestrictMouseToInsideMyRectTransform : MonoBehaviour
	{
		private RectTransform _rectTransform;
		private Canvas _canvas;
		private FocusChecker _focusChecker;

		private void Start()
		{
			_focusChecker = FocusChecker.Instance;
			_rectTransform = transform as RectTransform;
			_canvas = GetComponentInParent<Canvas>();
			Debug.Assert(_canvas != null);

			if (Application.isEditor)
			{
				enabled = false;
			}
		}

		private void Update()
		{
			if(_focusChecker.AppIsFocused)
				ClampMouseToRect();
		}

		private void LateUpdate()
		{
			if(_focusChecker.AppIsFocused)
				ClampMouseToRect();
		}

		private void ClampMouseToRect()
		{
			var mouse = Mouse.current;
			var pos = mouse.position.ReadValue();
			var rect = _rectTransform.GetScreenSpaceRect(_canvas);
			if (!rect.Contains(pos))
			{
				var clamped = new Vector2(Mathf.Clamp(pos.x, rect.xMin, rect.xMax),
					Mathf.Clamp(pos.y, rect.yMin, rect.yMax));
				mouse.WarpCursorPosition(clamped);
			}
		}
	}
}