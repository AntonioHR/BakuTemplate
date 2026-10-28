using UnityEngine;

namespace PointNSheep.BakuEngine.GameStructure.CoreScenes
{
	public interface ICoreScenesTransitionPresenter
	{
		public Awaitable PresentDefaultIn();
		public Awaitable PresentDefaultOut();
		
		public Awaitable PresentSessionRootIn() => PresentDefaultIn();
		public Awaitable PresentSessionRootOut() => PresentDefaultOut();

		public Awaitable PresentMainMenuIn() => PresentDefaultIn();
		public Awaitable PresentMainMenuOut() => PresentDefaultOut();

	}
}