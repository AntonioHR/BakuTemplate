using System;
using UnityEngine;

namespace PointNSheep.BakuEngine.UI
{
	[RequireComponent(typeof(Canvas))]
	public class FindMainCameraForCanvas : MonoBehaviour
	{
		private Canvas _canvas;

		private void Start()
		{
			_canvas = GetComponent<Canvas>();
			_canvas.worldCamera = Camera.main;
		}
	}
}