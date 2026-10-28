using PointNSheep.BakuEngine.GameStructure.Chapters.SaveData;

namespace PointNSheep.BakuEngine.GameStructure.Chapters
{
	public abstract class ChapterSystem<T> : IChapterSystem where T : ChapterSaveDataModule, new()
	{
		public void Initialize(ChapterSaveData saveData)
		{
			var module = saveData.GetOrCreateModule<T>();

			Initialize(module);
		}
		public void CommitDataToSave(ChapterSaveData saveData)
		{
			saveData.UpdateModule<T>(ApplySaveData);
		}


		protected abstract void Initialize(T saveData);
		protected abstract void ApplySaveData(T saveDataModule);
	}
	public abstract class ChapterSystem : IChapterSystem
	{
		public void Initialize(ChapterSaveData saveData)
		{
			Initialize();
		}

		public void CommitDataToSave(ChapterSaveData saveData)
		{
			CommitData();
		}

		protected abstract void Initialize();
		protected abstract void CommitData();
	}
}