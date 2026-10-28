using System.Linq;
using PointNSheep.BakuEngine.Debugging;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.UI
{
	public abstract class PopupInstaller : MonoInstaller
	{
		
	}
	public abstract class PopupInstaller<TViewController, TView> : PopupInstaller
	{
		public override void InstallBindings()
		{
			Container.BindInterfacesAndSelfTo<TViewController>().AsSingle();
			Container.BindInterfacesAndSelfTo<TView>().FromComponentInHierarchy().AsSingle();
		}
	}
}