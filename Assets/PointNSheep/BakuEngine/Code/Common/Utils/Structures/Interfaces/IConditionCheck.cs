namespace PointNSheep.BakuEngine.Utils {
    public interface IConditionCheck {
        bool Perform();
    }

    public interface IConditionCheck<in T> {
        bool Perform(T target);
    }
}
