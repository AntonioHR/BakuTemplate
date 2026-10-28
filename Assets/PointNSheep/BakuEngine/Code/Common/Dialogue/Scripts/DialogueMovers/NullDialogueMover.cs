using System;
using PointNSheep.Common.Dialogue;
using UnityEngine;

namespace PointNSheep.BakuEngine.Dialogue.Scripts.DialogueMovers
{
	public class NullDialogueMover : MonoBehaviour, IDialogueMover
	{
		public bool IsMoving => false;
		public void MoveTo(Vector3 target, Action<bool> callback, float? speed, bool flip, string animation)
		{
			//Do nothing
			callback?.Invoke(true);
		}

		public void WarpTo(Vector3 position, bool applyZ)
		{
			//Do nothing
		}

		public void LookAtDirection(Vector3 direcion)
		{
			//Do nothing
		}
	}
}