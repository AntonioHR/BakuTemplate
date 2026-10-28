using UnityEngine;

namespace PointNSheep.BakuEngine.Utils
{
    public struct Count
    {
        public int Value {get; private set;}
        public bool HasAny => Value > 0;
        public bool CountUp()
        {
            Value++;
            return Value == 1;
        }
        public bool CountDown()
        {
            Value--;
            Debug.Assert(Value >= 0, "Can't count down lower than zero");
            return Value == 0;
        }
    }
}