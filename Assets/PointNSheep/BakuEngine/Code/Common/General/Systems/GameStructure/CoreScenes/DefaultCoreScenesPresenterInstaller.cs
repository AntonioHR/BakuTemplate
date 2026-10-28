using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.GameStructure.CoreScenes
{
	[CreateAssetMenu(menuName = "BakuEngine/Installers/Core Scenes Presenter")]
	public class DefaultCoreScenesPresenterInstaller : ScriptableObjectInstaller
	{
		public override void InstallBindings()
		{
			base.InstallBindings();
			Container.BindInterfacesAndSelfTo<DefaultCoreScenesPresenter>().AsSingle();
		}
	}
}