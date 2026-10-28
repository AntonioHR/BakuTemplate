using PointNSheep.BakuEngine.GameStructure.Chapters;
using PointNSheep.BakuEngine.UI;
using UnityEngine;

namespace PointNSheep.BakuEngine.LinearWorlds
{
	public class BasicTrialChapterEndViewController : PopupViewViewController<BasicTrialChapterEndPopupView>
	{
		public async Awaitable ShowResult(IChapterDefinition defintion)
		{
			View.Show(defintion);
			await AwaitUntilClosed();
		}
	}
}