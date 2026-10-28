using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace PointNSheep.BakuEngine.UI.Highlight
{
	public class UiHighlighter
	{
		[Serializable]
		public class Setup
		{
			public int sortingOrder = 999;
			public List<UiHighlightEffect> effects;
		}
		
		private readonly Setup _setup;
		private readonly Dictionary<RectTransform, HighlightInstance> _highlights = new Dictionary<RectTransform, HighlightInstance>();

		public UiHighlighter(Setup setup)
		{
			_setup = setup;
		}

		public void AddHighlight(RectTransform targetRect)
		{
			if (_highlights.ContainsKey(targetRect))
			{
				Debug.LogError($"Highlight already exists for {targetRect.name}", targetRect);
				return;
			}
			var instance = new HighlightInstance()
			{
				TargetRect = targetRect,
				Canvas = CreateAndConfigureCanvas(targetRect)
			};

			foreach (var effect in _setup.effects)
			{
				effect.Apply(instance.TargetRect);
			}
			
			_highlights.Add(targetRect, instance);
		}
		public void RemoveHighlight(RectTransform targetRect)
		{
			if (_highlights.TryGetValue(targetRect, out var instance))
			{
				ClearHighlight(instance);
				_highlights.Remove(targetRect);
			}
			else
			{
				Debug.LogError($"Highlight not found for {targetRect.name}", targetRect);
			}
		}
		public void ClearAllHighlights()
		{
			foreach (var kvp in _highlights)
			{
				ClearHighlight(kvp.Value);
			}
			_highlights.Clear();
		}
		
		#region Helper Functions
		private Canvas CreateAndConfigureCanvas(RectTransform targetRect)
		{
			Debug.Assert(targetRect.GetComponent<Canvas>() == null);
			var canvas = targetRect.gameObject.AddComponent<Canvas>();
			canvas.renderMode = RenderMode.ScreenSpaceCamera;
			canvas.worldCamera = Camera.main;
			canvas.overrideSorting = true;
			canvas.sortingOrder = _setup.sortingOrder;

			return canvas;
		}
		private void ClearHighlight(HighlightInstance instance)
		{
			ClearCanvas(instance.Canvas);
				
			foreach (var effect in _setup.effects)
			{
				effect.Remove(instance.TargetRect);
			}
		}
		private void ClearCanvas(Canvas instanceCanvas)
		{
			//Destroy the canvas, not the object
			Object.Destroy(instanceCanvas);
		}
		#endregion

		private class HighlightInstance
		{
			public RectTransform TargetRect;
			public Canvas Canvas;
		}
	}
}