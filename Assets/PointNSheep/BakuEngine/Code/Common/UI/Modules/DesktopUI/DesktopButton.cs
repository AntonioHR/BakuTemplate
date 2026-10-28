using System;
using PointNSheep.BakuEngine.Input;
using PointNSheep.BakuEngine.Utils;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Zenject;

namespace PointNSheep.BakuEngine.UI.DesktopUI
{
	public class DesktopButton : Button
	{
		public bool ignoreSelection;
		public bool requireDoubleClick = true;
		public event Action DesktopSubmit;
		public Observable<ButtonState> State;
		private bool _isPointerInside;
		private SelectionState _selectionState;
		[Inject]
		private IControlSchemeSource _controlSchemeSource;

		private bool _evSystemSelected;

		protected override void DoStateTransition(SelectionState state, bool instant)
		{
			base.DoStateTransition(state, instant);

			// Check if interactable value has changed
			_selectionState = state;
			RefreshState();
		}

		private void RefreshState()
		{
			State.Value = GetFromSelectionState(_selectionState);
		}

		public override void OnPointerClick(PointerEventData eventData)
		{
			if (eventData.clickCount == 2 || !requireDoubleClick)
			{
				base.OnPointerClick(eventData);
				DesktopSubmit?.Invoke();
			}
		}

		public override void OnPointerEnter(PointerEventData eventData)
		{
			base.OnPointerEnter(eventData);
			_isPointerInside = true;
			RefreshState();
		}

		public override void OnPointerExit(PointerEventData eventData)
		{
			base.OnPointerExit(eventData);
			_isPointerInside = false;
			RefreshState();
		}

		public override void OnSelect(BaseEventData eventData)
		{
			_evSystemSelected = true;
			base.OnSelect(eventData);
		}

		public override void OnDeselect(BaseEventData eventData)
		{
			_evSystemSelected = false;
			base.OnDeselect(eventData);
		}

		public override void OnSubmit(BaseEventData eventData)
		{
			base.OnSubmit(eventData);
			if (eventData.currentInputModule.GetType() == typeof(StandaloneInputModule))
			{
				DesktopSubmit?.Invoke();
			}
		}

		private ButtonState GetFromSelectionState(SelectionState state)
		{
			switch (state)
			{
				case SelectionState.Normal:
					return ButtonState.Normal;
				case SelectionState.Highlighted:
					return ButtonState.Hover;
				case SelectionState.Pressed:
				case SelectionState.Selected:
					if (!ignoreSelection || _controlSchemeSource.ActiveControlScheme == ControlSchemeId.Gamepad)
						return ButtonState.Selected;
					else 
						return (_isPointerInside || IsPressed()) ? ButtonState.Hover : ButtonState.Normal;
				case SelectionState.Disabled:
					//Do not check IsInteractable() because we want to ignore the canvasgroup interaction state here
					return interactable ? ButtonState.Normal : ButtonState.Disabled;
				default:
					throw new ArgumentOutOfRangeException(nameof(state), state, null);
			}
		}
	}
}