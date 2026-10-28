using PointNSheep.BakuEngine.Views.MainMenu;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.UI.MVC
{
	public class ViewMonoInstaller<TView, TViewController> : MonoInstaller 
		where TViewController: IViewController<TView>
		where TView : IView
	{
		[SerializeField] private TView viewInstance;

		public override void InstallBindings()
		{
			Container.Bind<TView>().FromInstance(viewInstance);
			Container.BindInterfacesAndSelfTo<TViewController>().AsSingle().NonLazy();
		}
	}
}