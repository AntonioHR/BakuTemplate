using PointNSheep.BakuEngine.CharacterControls.Core;
using PointNSheep.BakuEngine.Utils;

namespace PointNSheep.BakuEngine.CharacterControls
{
    public abstract class ActionCostNodeBase : CostNodeBase, IActionCost
    {
        public string failedAttemptTriggerOverride;
        
        private const float FAILED_ATTEMPT_COUNTDOWN = .25f;
        private Timer failedCostTimer;
        private int failedAttemptFrame;
        
        
        public bool CanCollect(ActionContext context)
        {
            bool result = CollectCheck(context);
            
            if(!result)
                OnFailedAttemptByCost(context);

            return result;
        }
        
        protected abstract bool CollectCheck(ActionContext context);
        public abstract void Collect(ActionContext context);
        
        
        
        private void OnFailedAttemptByCost(ActionContext context)
        {
            int lastFailedFrame = failedAttemptFrame;
            failedAttemptFrame = UnityEngine.Time.frameCount;
            if(failedAttemptFrame - lastFailedFrame < MinFrameInterval)
                return;
            if (failedCostTimer == null)
                failedCostTimer = Timer.CreateWithInfiniteElapsed();
            if(!failedCostTimer.CountdownOver)
                return;
            failedCostTimer.StartCountdown(FAILED_ATTEMPT_COUNTDOWN);
            string triggerId = !string.IsNullOrEmpty(failedAttemptTriggerOverride) ? failedAttemptTriggerOverride : DefaultTriggerOverride;
            if (!string.IsNullOrEmpty(triggerId)) {
                context.ComboActionsController._idTriggerContextCache.FireTrigger(triggerId);
            }
        }

        private const int MinFrameInterval = 3;

        public virtual string DefaultTriggerOverride => "";
    }
}