namespace PointNSheep.BakuEngine.Utils {
    public class ToggleByConditionsTrigger : ITrigger {
        public IConditionCheck conditionCheck;
        public IToggle[] toggles;
        public void Fire() {
            bool result = conditionCheck.Perform();
            foreach (var t in toggles) {
                t.SetOn(result);
            }
        }
    }
}
