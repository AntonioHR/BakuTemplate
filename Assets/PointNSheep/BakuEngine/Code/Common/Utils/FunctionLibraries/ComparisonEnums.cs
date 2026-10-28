using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PointNSheep.BakuEngine.Utils {
    public static class ComparisonEnums
    {
        public enum BooleanOperation {
            Or,
            And,
            Xor,
            Not
        }

        public static bool Evaluate(this BooleanOperation op, params bool[] values) {
            return op switch
            {
                BooleanOperation.Or => values.Any(b => b == true),
                BooleanOperation.And => values.All(b => b == true),
                BooleanOperation.Xor => values[0] ^ values[1],
                BooleanOperation.Not => !values[0],
                _ => throw new ArgumentOutOfRangeException(nameof(op), op, null)
            };
        }
        
        
        public enum FloatComparison {
            LessThen,
            LessThenOrEqApprox,
            GreaterThen,
            GreaterThenOrEqApprox,
            ApproximatelyEqual
        }

        public static bool Evaluate(this FloatComparison op, params float[] values) {
            return op switch
            {
                FloatComparison.LessThen => values[0] < values[1] && !Mathf.Approximately(values[0], values[1]),
                FloatComparison.LessThenOrEqApprox => values[0] < values[1] || Mathf.Approximately(values[0], values[1]),
                FloatComparison.GreaterThen => values[0] > values[1] && !Mathf.Approximately(values[0], values[1]),
                FloatComparison.GreaterThenOrEqApprox => values[0] > values[1] || Mathf.Approximately(values[0], values[1]),
                FloatComparison.ApproximatelyEqual => Mathf.Approximately(values[0], values[1]),
                _ => throw new ArgumentOutOfRangeException(nameof(op), op, null)
            };
        }
        
        
        public enum IntegerComparison {
            LessThen,
            LessThenOrEq,
            GreaterThen,
            GreaterThenOrEq,
            Equal
        }

        public static bool Evaluate(this IntegerComparison op, params int[] values) {
            return op switch
            {
                IntegerComparison.LessThen => values[0] < values[1],
                IntegerComparison.LessThenOrEq => values[0] <= values[1],
                IntegerComparison.GreaterThen => values[0] > values[1],
                IntegerComparison.GreaterThenOrEq => values[0] >= values[1],
                IntegerComparison.Equal => values[0] == values[1],
                _ => throw new ArgumentOutOfRangeException(nameof(op), op, null)
            };
        }
    }
}