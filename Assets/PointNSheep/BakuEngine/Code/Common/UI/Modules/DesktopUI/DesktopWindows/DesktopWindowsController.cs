using System;
using PointNSheep.BakuEngine.GameStructure.Registries;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.UI.DesktopUI
{
	public class DesktopWindowsController : IDisposable
	{
		public Observable<bool> DesktopFocused = new Observable<bool>(true);
		public Action FocusedOnUI;
		private readonly SingleRegistry<IDesktopWindow> _openWindow;
		private readonly SingleRegistry<IDesktopDialogBox> _openDialog;

		public DesktopWindowsController(SingleRegistry<IDesktopWindow> openWindow, SingleRegistry<IDesktopDialogBox> openDialog)
		{
			_openWindow = openWindow;
			_openDialog = openDialog;
		}

		[Inject]
		private void Init()
		{
			_openWindow.CurrentChangedFromTo += OnOpenWindowChanged;
			_openDialog.CurrentChangedFromTo += OnOpenDialogChanged;
		}
		public void Dispose()
		{
			if(_openWindow.Current != null)
				_openWindow.Current.Close();
		}
		private void OnOpenDialogChanged(IDesktopDialogBox from, IDesktopDialogBox to)
		{
			if (to != null)
			{
				OnDialogOpen();
			}

			RefreshDesktopFocused();
		}

		private void OnOpenWindowChanged(IDesktopWindow from, IDesktopWindow to)
		{
			if (from != null)
			{
				from.Close();
			}
			if(to != null)
				FocusOnWindow();
			RefreshDesktopFocused();
		}
		private void RefreshDesktopFocused()
		{
			DesktopFocused.Value = _openWindow.Current == null && _openDialog.Current == null;
		}
		
		public bool TryGetWindow<T>(out T result) where T : Component
		{
			if (_openWindow.Current == null)
			{
				result = null;
				return false;
			}

			result = _openWindow.Current.GetComponent<T>();
			return result != null;
		}
		public void FocusOnWindow()
		{
			FocusedOnUI?.Invoke();
		}
		//Could later expand this to have its own type and a registry
		private void OnDialogOpen()
		{
			FocusedOnUI?.Invoke();
		}
	}
}