using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.LinearWorlds
{
	public abstract class RunFromRoomSetup : MonoBehaviour
	{
		[Inject]
		private RunFromRoomState _state;

		[Inject]
		private void Inject()
		{
			if (_state.TryConsume())
				OnRunFromRoom();
		}

		protected abstract void OnRunFromRoom();
	}
}