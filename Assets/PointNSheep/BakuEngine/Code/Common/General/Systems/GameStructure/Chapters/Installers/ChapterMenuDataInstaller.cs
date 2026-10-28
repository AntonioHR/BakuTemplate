using Zenject;

namespace PointNSheep.BakuEngine.GameStructure.Chapters
{
	public class ChapterMenuDataInstaller<TSource, TBuilder, TRoom>  : Installer
		where TSource : LevelSelectDataSource<TBuilder, TRoom>
		where TBuilder:RoomDataBuilder<TRoom>
		where TRoom : RoomData
	{
		public override void InstallBindings()
		{
			Container.BindInterfacesAndSelfTo<TSource>().AsSingle();
		}
	}
}