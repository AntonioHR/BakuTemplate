using System.Collections.Generic;
using PointNSheep.BakuEngine.Core;
using PointNSheep.BakuEngine.Utils;

namespace PointNSheep.BakuEngine.UI.Focus
{
    
    [ProjectService]
    public class FocusManager : BakuService<FocusConfigs>, IFocusTargeter
    {
        FocusChangeContextImpl currChangeContext;
        private List<FocusTarget> targets = new List<FocusTarget>();

        private Observable<FocusTarget> target;

        public FocusManager(FocusConfigs configs) : base(configs)
        {
            target = new Observable<FocusTarget>(null, OnTargetChanged);
        }

        public FocusTarget CurrentTarget => target.Value;

        private void OnTargetChanged(FocusTarget previousValue, FocusTarget newValue)
        {
            currChangeContext.From = previousValue;
            currChangeContext.To = newValue;

            if (previousValue != null)
                previousValue.OnUnfocused(currChangeContext);

            if (newValue != null)
                newValue.OnFocused(currChangeContext);

            if(Configs.hasTargetVar != null)
                Configs.hasTargetVar.ForceValueTo(newValue != null);
        }

        public void Push(FocusTarget t)
        {
            currChangeContext = new FocusChangeContextImpl
            {
                GoingUp = false
            };

            targets.Remove(t);
            targets.Add(t);
            
            RefreshTarget();
        }

        public void Pop(FocusTarget t)
        {
            currChangeContext = new FocusChangeContextImpl
            {
                GoingUp = true
            };

            targets.Remove(t);
            RefreshTarget();
        }

        private void RefreshTarget()
        {
            target.Value = targets.Count == 0 ? null : targets[^1];
        }

        public bool IsOnStack(FocusTarget focusTarget)
        {
            return targets.Contains(focusTarget);
        }
    }
}