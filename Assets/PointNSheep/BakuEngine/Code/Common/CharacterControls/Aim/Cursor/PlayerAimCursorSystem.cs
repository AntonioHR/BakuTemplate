using System;
using PointNSheep.BakuEngine.ComponentToggles;
using PointNSheep.BakuEngine.UI;
using PointNSheep.BakuEngine.UI.CursorArea;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.CharacterControls
{
	public class PlayerAimCursorSystem : IDisposable
	{
		private readonly PlayerAimCapabilities _capabilities;
		private readonly PopupSpawnService _popupSpawnService;
		private CursorAreaPopup _cursorArea;
		private PlayerAimCursor _cursor;
		public PlayerAimCursor Cursor => _cursor;
		
		public PlayerAimCursorSystem(PlayerAimCapabilities capabilities, PopupSpawnService popupSpawnService)
		{
			_capabilities = capabilities;
			_popupSpawnService = popupSpawnService;
		}


		[Inject]
		public void Initialize()
		{
			_cursorArea = _popupSpawnService.SpawnSimplePopupView<CursorAreaPopup>();
			SpawnCursor();
			_capabilities.ShowAimCursor.Bind(_cursor.gameObject);
		}
		private void SpawnCursor()
		{
			_cursor = _cursorArea.SpawnCursor();
			_cursor.followObject.target = AimTarget.Instance.transform;
		}

		public void Dispose()
		{
			_cursorArea.Close();
		}
	}
}