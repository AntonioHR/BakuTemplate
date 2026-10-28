using System;
using UnityEngine.InputSystem;
using Zenject;

namespace PointNSheep.BakuEngine.Views.ChapterSelect.LevelSelectView
{
	public class SwitchChapterOnInput : IDisposable
	{
		private readonly LevelSelectPopupView _view;
		private readonly LevelSelectViewController _controller;

		public SwitchChapterOnInput(LevelSelectPopupView view, LevelSelectViewController controller)
		{
			_view = view;
			_controller = controller;
		}

		[Inject]
		private void Initialize()
		{
			_view.PreviousChapterAction.performed += OnPreviousInput;
			_view.NextChapterAction.performed += OnNextInput;
		}

		public void Dispose()
		{
			_view.PreviousChapterAction.performed -= OnPreviousInput;
			_view.NextChapterAction.performed -= OnNextInput;
		}

		private void OnNextInput(InputAction.CallbackContext obj)
		{
			_controller.SelectNextChapter();
		}

		private void OnPreviousInput(InputAction.CallbackContext obj)
		{
			_controller.SelectPreviousChapter();
		}
	}
}