using System;
using PointNSheep.BakuEngine.UI.MVC;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.UI
{
	public abstract class PopupViewViewController<T> : IViewController<T> where T : PopupView
	{
		public event Action Closed;

		[Inject] protected T View;


		//Interface Implementations
		[Inject]
		private void Setup()
		{
			View.Closed += View_OnClosed;
			Initialize();
		}
		//Public API
		public void Close()
		{
			View.Close();
		}

		public void CloseNoEffects()
		{
			View.CloseNoEffects();
		}
		
		//Utilities
		protected async Awaitable AwaitUntilClosed()
		{
			AwaitableCompletionSource acs = new AwaitableCompletionSource();
			Closed += acs.SetResult;
			await acs.Awaitable;
		}
		public virtual void OnSpawned()
		{
		}


		//Virtual Functions
		protected virtual void Initialize()
		{
		}

		protected virtual void OnClosed()
		{
		}

		//Listeners
		private void View_OnClosed(PopupCloseParameters popupCloseParameters)
		{
			Closed?.Invoke();
			OnClosed();
		}

	}
}