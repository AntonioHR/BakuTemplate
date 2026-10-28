// using System;
// using System.Collections.Generic;
// using System.Linq;
// using TriInspector;
//
// namespace PointNSheep.BakuEngine.Common.Blackboards.Core
// {
//     [Serializable]
//     public class ConditionNode
//     {
//         public enum Mode { AtomicCondition, And, Or }
//
//         public Mode mode;
//         [ShowIf(nameof(IsLeaf))]
//         public Condition self;
//
//
//         [ShowIf(nameof(IsBranch))]
//         public bool invertExpression;
//         [ShowIf(nameof(IsBranch))]
//         public List<ConditionNode> children;
//
//
//         private bool IsBranch => !IsLeaf;
//         private bool IsLeaf => mode == Mode.AtomicCondition;
//
//         public IEnumerable<BlackboardVariable> AllVariables
//         {
//             get
//             {
//                 //This could be made more efficient by using a walker and building a list
//                 if (IsLeaf)
//                     return new[] { self.targetVariable };
//                 else
//                     return children.SelectMany(c => c.AllVariables);
//             }
//         }
//
//         public bool Refresh()
//         {
//             if (IsLeaf)
//             {
//                 children.Clear();
//                 return self.Refresh();
//             }
//             else
//             {
//                 bool childRefreshed = false;
//                 foreach (var item in children)
//                 {
//                     if (item.Refresh())
//                         childRefreshed = true;
//                 }
//                 return childRefreshed;
//             }
//         }
//
//         public bool PerformCheck()
//         {
//             switch (mode)
//             {
//                 case Mode.AtomicCondition:
//                     return self.PerformCheck();
//                 case Mode.And:
//                     return children.Aggregate(true, (val, child) => child.PerformCheck() && val) ^ invertExpression;
//                 case Mode.Or:
//                     return children.Aggregate(false, (val, child) => child.PerformCheck() || val) ^ invertExpression;
//                 default:
//                     throw new NotImplementedException();
//
//             }
//         }
//     }
// }