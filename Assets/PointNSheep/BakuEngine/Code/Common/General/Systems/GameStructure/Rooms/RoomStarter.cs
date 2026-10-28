using PointNSheep.BakuEngine.GameStructure.Data;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.GameStructure
{
	public class RoomStarter : MonoBehaviour
	{
		[Inject]
		private IRoomRuntime _room;

		private void Start()
		{
			_room.Begin();
		}
	}
}