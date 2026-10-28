using System;
using System.Linq;
using PointNSheep.BakuEngine.Combat.BulletSystem.Core;
using PointNSheep.BakuEngine.Utils;
using PointNSheep.Common.Utils;
using UnityEngine;
using UnityEngine.Serialization;

namespace PointNSheep.BakuEngine.Combat.BulletSystem.Utils.ShotMods
{
    [Serializable]
    public class AddDamageModifiersShotMod : IShotModifier {
        [Serializable]
        public class VarEntry
        {
            public string entry;
            [SerializeReference]
            public IConditionCheck<ShotContext>[] conditions;
        }

        public VarEntry[] entries;

        public void BeforePrepare(ShotContext context)
        {
        }
        public void AfterPrepare(ShotContext context) {
            var blackboard = context.shooter.Blackboard;
            foreach (var tag in entries)
            {
                var stat = blackboard.Get<StatVariable>(tag.entry);
                if(entries.All(e=>e.conditions.All(c=>c.Perform(context))))
                    context.ExtraStats.DamageModsStat.CopyModifiersFrom(stat);
            }
        }
    }
}