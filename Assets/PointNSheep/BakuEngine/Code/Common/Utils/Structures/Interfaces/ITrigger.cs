namespace PointNSheep.BakuEngine.Utils {
    public interface ITrigger {
        void Fire();
    }

    public interface ITrigger<in T> {
        void Fire(T context);
    }

}
