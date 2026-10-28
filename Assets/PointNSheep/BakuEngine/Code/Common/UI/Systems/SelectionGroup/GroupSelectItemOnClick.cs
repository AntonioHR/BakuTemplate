using System;
using UnityEngine;
using UnityEngine.UI;

namespace PointNSheep.BakuEngine.UI.SelectionGroup
{
	[RequireComponent(typeof(ISelectionElement))]
	[RequireComponent(typeof(Button))]
	public class GroupSelectItemOnClick : MonoBehaviour
	{
		private Button _button;
		private ISelectionElement _selEl;
		private ISelectionGroupNotifiable _owner;

		private void Awake()
		{
			_selEl = GetComponent<ISelectionElement>();
			_owner = GetComponentInParent<SelectionGroup>();
			_button = GetComponent<Button>();
			_button.onClick.AddListener(Select);
		}

		private void Select()
		{
			if(isActiveAndEnabled)
				_owner.OnItemSelected(_selEl);
		}
	}
}