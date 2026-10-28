namespace PointNSheep.BakuEngine.Utils
{
    public class SelfDestructTrigger: BakuTriggerBase
    {
        protected override void OnTriggered() {
            Destroy(gameObject);
        }
    }
}