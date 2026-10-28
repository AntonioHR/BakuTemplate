using System.Linq;
using PointNSheep.BakuEngine.GameStructure.Chapters;
using PointNSheep.BakuEngine.IdSets;
using UnityEngine;

namespace PointNSheep.BakuEngine.LinearWorlds
{
	public abstract class ChapterAssetBase : ScriptableObject, IIdSetSource
	{
		public abstract IChapterDefinition ChapterDefinition { get; }
		public string[] GetIds()
		{
			return ChapterDefinition.Rooms.Select(r => r.RoomId.key).ToArray();
		}
	}
}