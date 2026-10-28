using System.Linq;
using UnityEngine;

namespace PointNSheep.BakuEngine.UI
{
	public static class GlobalCanvasIdsEditorHelper
	{
        
		#region Static Ids Cache
		private static GlobalCanvasConfigs _staticConfigsCache;
		private static string[] _canvasIdsStaticCache;

		public static string[] _GetCanvasIdsStatic()
		{
			if (_staticConfigsCache == null)
				_FindStaticCanvasConfigs();

			return _canvasIdsStaticCache;
		}
		public static void _OnConfigsRefreshEditor(GlobalCanvasConfigs configs)
		{
			if(_staticConfigsCache == configs)
			{
				_RefreshStaticIds();
			}
		}


		private static void _FindStaticCanvasConfigs()
		{
			_staticConfigsCache = Resources.LoadAll<GlobalCanvasConfigs>("").First();
			_RefreshStaticIds();
		}
		private static void _RefreshStaticIds()
		{
			_canvasIdsStaticCache = new [] { _staticConfigsCache.defaultCanvasConfigs }.Concat(
					_staticConfigsCache.canvasConfigs)
				.Select(c=>c.id).ToArray();
		}
		#endregion


	}
}