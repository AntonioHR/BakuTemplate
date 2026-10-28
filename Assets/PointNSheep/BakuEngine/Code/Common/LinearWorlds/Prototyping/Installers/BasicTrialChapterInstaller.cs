using PointNSheep.BakuEngine.GameStructure.Chapters;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.LinearWorlds
{
	public class BasicTrialChapterInstaller : MonoInstaller
	{
		public override void InstallBindings()
		{
			Container.Install<LinearWorldChapterInstaller>();

			Container.BindInterfacesAndSelfTo<BasicRoomTrialChapterDefinition>()
				.FromResolveGetter<IChapterFlowManager, BasicRoomTrialChapterDefinition>(
					manager =>
					{
						Debug.Assert(manager.ActiveChapterDefinition != null);
						return manager.ActiveChapterDefinition as BasicRoomTrialChapterDefinition;
					});
			Container.Bind<ILinearWorld>()
				.FromResolveGetter<ISource<ILinearWorld>>(
					s =>
					{
						Debug.Assert(s != null);
						var target = s.GetTarget();
						Debug.Assert(target != null);
						return s.GetTarget();
					});
			Container.BindInterfacesAndSelfTo<BasicTrialRoomPresenter>().AsSingle();
			Container.BindInterfacesAndSelfTo<BasicTrialChapterEndPresenter>().AsSingle();
		}
	}
}