using System;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.UI.DesktopUI
{
	[RequireComponent(typeof(DesktopDropdown))]
	public class DropdownExpandToggles : MonoBehaviour
	{
		[SerializeReference]
		public IToggle[] expandedToggles;

		private DesktopDropdown _dropdown;
		
		private void Awake()
		{
			if(_dropdown== null)
				_dropdown = GetComponentInParent<DesktopDropdown>();
			
			_dropdown.expanded.AddListener(OnExpand);
			_dropdown.collapsed.AddListener(OnCollapsed);
		}
		private void OnExpand()
		{
			expandedToggles.SetAllTo(true);
		}

		private void OnCollapsed()
		{
			expandedToggles.SetAllTo(false);
		}

	}
}