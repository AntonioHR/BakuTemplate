using PointNSheep.BakuEngine.GameStructure.Chapters.SaveData;

namespace PointNSheep.BakuEngine.GameStructure.Chapters
{
	public interface IChapterSystem
	{
		public void Initialize(ChapterSaveData saveData);
		
		public void CommitDataToSave(ChapterSaveData saveData);
	}
}