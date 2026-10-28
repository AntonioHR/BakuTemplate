
using PointNSheep.BakuEngine.BakuVars;
using UnityEngine;

namespace PointNSheep.BakuEngine.BakuVars
{
    [CreateAssetMenu(menuName = "Common/Variables/Trigger")]
    public class TriggerVariable : BakuVar<int>
    {
        public void Fire()
        {
            TypedValue++;
        }
        
        public class TriggerVariableCheckNode : LeafNode<TriggerVariable> {
            public enum Check{ HasTriggered }
            public Check check;
            public override bool Evaluate() {
                Debug.Assert(check == Check.HasTriggered);
                return ((int)variable.GetRawValue()) > 0;
            }
        }
    }
}