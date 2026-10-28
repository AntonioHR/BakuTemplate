using PointNSheep.BakuEngine.GameStructure;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.LinearWorlds
{
	[CreateAssetMenu(menuName = "BakuEngine/Installers/ChapterPersistenceInstaller")]
	public class ChapterPersistenceInstaller : ScriptableObjectInstaller
	{
		public bool saveEveryRoom;
		public override void InstallBindings()
		{
			if(saveEveryRoom) 
				Container.BindInterfacesAndSelfTo<SaveProgressEveryRoom>().AsSingle().NonLazy();

			Container.BindInterfacesAndSelfTo<LinearWorldProgressRegistrationSystem>().AsSingle().NonLazy();
		}
	}
}