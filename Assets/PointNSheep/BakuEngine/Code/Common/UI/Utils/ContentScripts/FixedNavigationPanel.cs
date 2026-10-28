using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace PointNSheep.BakuEngine.UI
{
	public class FixedNavigationPanel : MonoBehaviour
	{
		public enum Direction { Horizontal, Vertical}

		public bool invertDirection;
		public Direction direction;
		[SerializeField]
		private bool skipNonInteractable = true;
		
		private Selectable[] _allSelectables;
		private List<Selectable> _interactableSelectables;

		private void Start()
		{
			_allSelectables = GetComponentsInChildren<Selectable>();
			SetupNavigation();
		}

		private void SetupNavigation()
		{
			_interactableSelectables = skipNonInteractable 
				? _allSelectables.Where(s => s.IsInteractable()).ToList()
				: _allSelectables.ToList();

			foreach (var selectable in _allSelectables)
			{
				var nav = new Navigation() { mode = Navigation.Mode.Explicit };
				selectable.navigation = nav;
			}

			for (int i = 0; i < _interactableSelectables.Count; i++)
			{
				var selectable = _interactableSelectables[i];
				var previous = i > 0 ? _interactableSelectables[i - 1] : null;
				var next = i + 1 < _interactableSelectables.Count ? _interactableSelectables[i + 1] : null;
				
				var nav = new Navigation() { mode = Navigation.Mode.Explicit };
				
				switch (direction)
				{
					case Direction.Horizontal:
						nav.selectOnLeft = !invertDirection ? previous : next;
						nav.selectOnRight = !invertDirection ? next : previous;
						break;
					case Direction.Vertical:
						nav.selectOnUp = !invertDirection ? previous : next;
						nav.selectOnDown = !invertDirection ? next : previous;
						break;
					default:
						throw new ArgumentOutOfRangeException();
				}
				
				selectable.navigation = nav;
			}
		}
	}
}