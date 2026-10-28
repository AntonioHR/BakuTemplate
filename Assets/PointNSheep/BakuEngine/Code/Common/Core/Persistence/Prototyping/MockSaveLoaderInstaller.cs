using PointNSheep.BakuEngine.Core.Persistence.Data.SaveSlots;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.Core.Persistence.Prototyping
{
	[CreateAssetMenu(menuName = "BakuEngine/Prototyping/MockSaveLoader")]
	public class MockSaveLoaderInstaller : ScriptableObjectInstaller
	{
		public SaveSlotContent mockContent;
		public SaveAccountHeader mockHeader;

		public override void InstallBindings()
		{
			Container.Bind<SaveSlotContent>().FromInstance(mockContent);
			Container.BindInterfacesAndSelfTo<MockSaveSlotContentLoaderService>().AsSingle();
			
			Container.Bind<SaveAccountHeader>().FromInstance(mockHeader);
			Container.BindInterfacesAndSelfTo<MockSaveAccountHeaderService>().AsSingle();
		}

		private void OnValidate()
		{
			for (int i = 0; i < mockHeader.saveSlots.Count; i++)
			{
				mockHeader.saveSlots[i].Index = i;
			}
		}
	}
}