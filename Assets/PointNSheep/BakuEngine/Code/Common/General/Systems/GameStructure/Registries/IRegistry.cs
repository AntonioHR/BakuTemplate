namespace PointNSheep.BakuEngine.GameStructure.Registries
{
	public interface IRegistry<in T>
	{
		void Register(T value);
		void Unregister(T runtime);
	}
}