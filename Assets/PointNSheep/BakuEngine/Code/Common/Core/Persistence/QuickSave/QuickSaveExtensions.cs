using CI.QuickSave;

namespace PointNSheep.BakuEngine.Core.Persistence.QuickSave
{
	public static class QuickSaveExtensions
	{
		
		public static T Read<T>(this QuickSaveReader reader)
		{
			return reader.Read<T>(typeof(T).FullName);
		}

		public static void Delete(string path)
		{
			QuickSaveRaw.Delete(path);
		}
	}
}