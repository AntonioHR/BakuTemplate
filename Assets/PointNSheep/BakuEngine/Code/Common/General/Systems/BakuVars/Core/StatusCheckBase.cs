using System;
using PointNSheep.BakuEngine.BakuVars;

namespace PointNSheep.BakuEngine.BakuVars
{
    [Serializable]
    public abstract class StatusCheckBase
    {
        public abstract bool PerformOn(BakuVar targetVariable);
    }
    public abstract class StatusCheckBase<T> : StatusCheckBase
    {
        public override bool PerformOn(BakuVar targetVariable)
        {
            return Perform((T)targetVariable.GetRawValue());
        }
    
        protected abstract bool Perform(T value);
    }

}