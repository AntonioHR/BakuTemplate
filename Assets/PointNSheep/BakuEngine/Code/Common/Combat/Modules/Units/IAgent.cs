namespace PointNSheep.BakuEngine.Combat.Units
{
    public interface IAgent
    {
        void End();
        bool enabled { get; set; }
    }
}