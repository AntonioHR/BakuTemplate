namespace PointNSheep.BakuEngine.Interactables
{
    public interface IProxyFor<T>
    {
        T Owner { get; }
    }
}
