using System;
using System.Collections.Generic;
using UnityEngine;

namespace PointNSheep.BakuEngine.GameStructure.Chapters.SaveData
{
	[Serializable]
	public class ChapterSaveData
	{
		public bool completed;
		public bool unlocked;
		[SerializeReference]
		public List<ChapterSaveDataModule> modules = new List<ChapterSaveDataModule>();

		public T GetOrCreateModule<T>() where T : ChapterSaveDataModule, new()
		{
			var found =  modules.Find(m => m is T) as T;
			if (found != null)
				return found;
			else
			{
				var newModule = new T();
				modules.Add(newModule);
				return newModule;
			}
		}

		public void UpdateModule<T>(Action<T> updateAction) where T : ChapterSaveDataModule, new()
		{
			if(modules is null)
				modules = new List<ChapterSaveDataModule>();

			T module = modules.Find(m => m is T module) as T;
			if (module == null)
			{
				module = new T();
				modules.Add(module);
			}

			updateAction(module);
		}
	}
}