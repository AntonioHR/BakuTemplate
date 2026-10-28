using System;
using System.Linq;
using PointNSheep.BakuEngine.GameStructure.Chapters;
using TriInspector;
using UnityEngine;

namespace PointNSheep.BakuEngine.LinearWorlds
{
	public abstract class ChapterAsset<T> : ChapterAssetBase where T : IChapterDefinition
	{
		[HideLabel]
		[InlineProperty]
		public T chapterDefinition;

		public override IChapterDefinition ChapterDefinition => chapterDefinition;

		protected virtual void OnValidate()
		{
			var repeatRooms = chapterDefinition.Rooms.GroupBy(r => r.RoomId)
				.Where(g => g.Count() > 1).ToArray();
			if (repeatRooms.Any())
			{
				Debug.LogError($"Issues found in Chapter {name}", this);
				foreach (var repeatRoom in repeatRooms)
				{
					Debug.LogError(
						$"Multiple Rooms with Id {repeatRoom.Key} found.({repeatRoom.Aggregate("", (s, r) => $"{s}{r.Title}, ")})");
				}
			}
			
			
			var sceneRefRepeats = chapterDefinition.Rooms.GroupBy(r => r.RoomId)
				.Where(g => g.Count() > 1).ToArray();
			if (repeatRooms.Any())
			{
				Debug.LogWarning($"Possible Scene Issues found in Chapter {name}", this);
				foreach (var repeatRoom in sceneRefRepeats)
				{
					Debug.LogWarning(
						$"Multiple Rooms with Scene Name {repeatRoom.Key} found.({repeatRoom.Aggregate("", (s, r) => $"{s}{r.Title}, ")}). Check if scene reference is broken"); }
			}
		}
	}
}