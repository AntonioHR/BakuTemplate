using System;
using PointNSheep.BakuEngine.CharacterControls;
using UnityEngine;

namespace PointNSheep.BakuEngine.Debugging
{
	public class DisableSystemCursor : MonoBehaviour 
	{
		public bool lockCursor = true;
		private void Awake()
		{
			Cursor.visible = false;
			Cursor.lockState = CursorLockMode.Confined;
		}
	}
}