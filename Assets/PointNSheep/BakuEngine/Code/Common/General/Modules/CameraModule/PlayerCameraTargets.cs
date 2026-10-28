using System;
using UnityEngine;

namespace PointNSheep.BakuEngine.CameraModule
{
	[Serializable]
	public class PlayerCameraTargets : IPlayerCameraTargets
	{
		[SerializeField]
		private Transform mainTarget;
		
		public Transform Main => mainTarget;
	}
}