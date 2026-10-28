using System;
using System.Collections.Generic;
using PointNSheep.BakuEngine.UI;
using UnityEngine;
using Zenject;
using Object = UnityEngine.Object;

namespace PointNSheep.Common.Dialogue
{
	public class InspectLinesService : IInspectLinesService
	{
		private readonly Configs _config;
		private readonly GlobalCanvasService _globalCanvasService;
		private Dictionary<Transform, SimpleTextBox> _inspectBoxes;
		private Transform _inspectParent;

		public InspectLinesService(Configs config, GlobalCanvasService globalCanvasService)
		{
			_config = config;
			_globalCanvasService = globalCanvasService;
			_inspectBoxes = new Dictionary<Transform, SimpleTextBox>();
		}

		[Inject]
		private void Init()
		{
			_inspectBoxes = new Dictionary<Transform, SimpleTextBox>();
			var canvas = _globalCanvasService.GetCanvas(_config.canvasId);
			_inspectParent = Object.Instantiate(_config.boxParentPrefab, canvas.transform).transform;
		}

		public void ShowInspect(Transform target, string text, bool instant, bool isChatbox)
		{
			var box = Object.Instantiate(_config.inspectPrefab, _inspectParent);
			box.SnapTo(target);
			box.ShowTextIndefinetly(text, instant);
			box.SetPinActive(isChatbox);
			_inspectBoxes.Add(target, box);
		}
		public void HideInspect(Transform transform)
		{
			if (_inspectBoxes.TryGetValue(transform, out var box))
			{
				box.Hide();
				_inspectBoxes.Remove(transform);
			}

		}
		public void ShowFlavour(Transform target, string text, float duration, bool instant)
		{
			var box = Object.Instantiate(_config.flavourPrefab, _inspectParent);
			box.SnapTo(target);
			box.ShowTextForTime(text, duration, instant);
		}


		[Serializable]
		public class Configs
		{
			public SimpleTextBox inspectPrefab;
			public SimpleTextBox flavourPrefab;
			public GameObject boxParentPrefab;
			public string canvasId;
		}
	}

	public interface IInspectLinesService
	{
		void ShowInspect(Transform target, string text, bool instant, bool isChatbox);
		void HideInspect(Transform transform);
	}
}