using System;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.Common
{
	public class GroupRoot : MonoBehaviour
	{
		public const string UninitializedName = "[ROOT - Uninitialized]";
		public const string RegularName = "[ROOT - {0}]";
		public const string CustomizedName = "[ROOT - {0} - {1} ]";
		
		

		[Inject]
		private Context _context;
		
		public void SetLabel(string label)
		{
			gameObject.name = string.Format(CustomizedName, _context, label);
		}

		public void SetGenericLabel()
		{
			gameObject.name = string.Format(RegularName, _context.name);
		}

		private void Awake()
		{
			SetGenericLabel();
		}
	}
}