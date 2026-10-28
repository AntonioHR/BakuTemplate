using System;
using System.Collections.Generic;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace PointNSheep.BakuEngine.Tilemaps
{
	[RequireComponent(typeof(Tilemap))]
	public class TilesetSwitcherToggle : BakuToggleBase
	{
		private Tilemap _tilemap;
		public List<SwitchPreset> switches;
		[Serializable]
		public class SwitchPreset
		{
			public TileBase tileDown;
			public TileBase tileUp;
		}

		protected override void Init(bool state)
		{
			_tilemap = GetComponent<Tilemap>();
		}

		protected override void Refresh(bool value)
		{
			foreach (var s in switches)
			{
				if (value)
				{
					_tilemap.SwapTile(s.tileDown, s.tileUp);
				}
				else
				{
					_tilemap.SwapTile(s.tileUp, s.tileDown);
				}
			}
		}
	}
}