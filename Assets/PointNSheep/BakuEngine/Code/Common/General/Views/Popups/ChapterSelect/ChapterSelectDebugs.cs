using System.Linq;
using PointNSheep.BakuEngine.Debugging;
using PointNSheep.BakuEngine.GameStructure.Chapters;
using PointNSheep.BakuEngine.UI;
using PointNSheep.BakuEngine.UI.DesktopUI;
using PointNSheep.BakuEngine.UI.MVC;
using PointNSheep.BakuEngine.Views.ChapterSelect.ChapterStarterView;
using PointNSheep.BakuEngine.Views.ChapterSelect.LevelSelectView;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.Views.ChapterSelect
{
	public class ChapterSelectDebugs : MonoBehaviour
	{
		[Inject]
		private ChapterProgressionRunner _runner;
		[Inject]
		protected DebugService DebugService;

		[Inject]
		private DiContainer _container;
		[Inject]
		private PopupSpawnService _popupSpawnService;
		[Inject]
		private DesktopWindowsController _windowsController;

		[Inject]
		private ILevelSelectDataSource _levelDataSource;

		protected virtual void OnGUI()
		{
			if(!DebugService.ShowDebugControls)
				return;
			
			GUILayout.Label("Chapter Select Debugs:");
			if (GUILayout.Button("Unlock All"))
			{
				_runner.UnlockAll();
				_levelDataSource.Refresh();
				
				RefreshView<LevelSelectViewController, LevelSelectPopupView>();
			}
		}
		
		
		protected void RefreshView<TController, TView>() 
			where TController : PopupViewViewController<TView>
			where TView: PopupView
		{
			if (_windowsController.TryGetWindow<TView>(out var window))
			{
				window.Close();
			}
			_popupSpawnService.SpawnPopupView<TController, TView>(_container);
		}
	}
}