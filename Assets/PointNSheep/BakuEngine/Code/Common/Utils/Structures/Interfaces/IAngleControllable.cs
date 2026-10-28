namespace PointNSheep.BakuEngine.Utils {
    public interface IAngleControllable {
        public bool Locked { get; }
        public void SetAngle(float value);
    }
}
