using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PointNSheep.BakuEngine.UI.DesktopUI
{
	[RequireComponent(typeof(RectTransform))]
	public class UIDesktopCursor : MonoBehaviour
	{
		public InputActionReference cursorActionRef;
		
		private RectTransform _rectTransform;
		private Canvas _myCanvas;
		private Vector2 _targetScreenPos;

		private void Awake()
		{
			_rectTransform = (RectTransform)transform;
			_myCanvas = GetComponentInParent<Canvas>();
		}

		private void LateUpdate()
		{
			_targetScreenPos = GetScreenPos();
			var targetAnchoredPos = _rectTransform.ScreenToAnchoredPosition(_myCanvas, _targetScreenPos);
			_rectTransform.anchoredPosition = targetAnchoredPos;
		}

		private Vector2 GetScreenPos()
		{
			return cursorActionRef.action.ReadValue<Vector2>();
		}
	}
}