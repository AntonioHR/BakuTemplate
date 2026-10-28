// using System;
// using UnityEngine;
//
// namespace PointNSheep.BakuEngine.Common.Blackboards.Core
// {
//     [Serializable]
//     public class Condition
//     {
//         public bool invert;
//         public BlackboardVariable targetVariable;
//         [SerializeReference]
//         public StatusCheckBase check;
//
//         public bool Refresh()
//         {
//             if (targetVariable != null)
//             {
//                 if (check == null || targetVariable.CheckType != check.GetType())
//                 {
//                     check = targetVariable.GenerateCheck();
//                     return true;
//                 }
//             }
//             return false;
//         }
//
//         public bool PerformCheck()
//         {
//             bool result = check.PerformOn(targetVariable) ^ invert;
//             return result;
//         }
//     }
// }