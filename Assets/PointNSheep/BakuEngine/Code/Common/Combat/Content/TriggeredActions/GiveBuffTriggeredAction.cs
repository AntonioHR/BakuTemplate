using System;
using PointNSheep.BakuEngine.BakuVars;
using PointNSheep.BakuEngine.Blackboards;
using PointNSheep.BakuEngine.Combat.ObjectBlackboard;
using PointNSheep.BakuEngine.Utils;
using PointNSheep.Common.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.Combat.Content.TriggeredActions
{
    [Serializable]
    public class GiveBuffTriggeredAction:ITriggeredAction
    {
        public BuffAsset buffAsset;

        public void Fire(BlackboardComponent context)
        {
            context.Blackboard.GetByTypeOrComponent<BuffHolder>(context.gameObject).AddBuff(buffAsset);
        }
    }
}