using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.Core.Persistence.Prototyping
{
	[CreateAssetMenu(menuName = "BakuEngine/Prototyping/MockPlayerName")]
	public class MockPlayerNameInstaller : ScriptableObjectInstaller
	{
		public MockPlayerName.Parameters parameters;

		public override void InstallBindings()
		{
			Container.Bind<MockPlayerName.Parameters>().FromInstance(parameters);
			Container.BindInterfacesAndSelfTo<MockPlayerName>().AsSingle();
		}
	}
}