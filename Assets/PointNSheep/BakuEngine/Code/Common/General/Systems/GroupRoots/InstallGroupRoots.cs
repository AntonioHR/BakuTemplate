using Zenject;

namespace PointNSheep.BakuEngine.Common
{
	public static class InstallGroupRoots
	{
		public static void BindGroupRoots(this DiContainer container)
		{
			container.Bind<GroupRoot>()
				.FromNewComponentOnNewGameObject().WithGameObjectName(GroupRoot.UninitializedName)
				.UnderTransformGroup("[Group Roots]")
				.AsTransient();
			
		}
	}
}