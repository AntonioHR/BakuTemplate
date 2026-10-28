using PointNSheep.BakuEngine.BakuVars;
using PointNSheep.BakuEngine.Blackboards;
using PointNSheep.BakuEngine.Combat.ObjectBlackboard;
using PointNSheep.BakuEngine.IdTriggers;
using PointNSheep.BakuEngine.MultiToggles;
using PointNSheep.Common.Utils;
using TriInspector;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.Combat.Content.Buffs {
    [CreateAssetMenu(menuName = "Common/Buffs/Trigger - By Id")]
    public class TriggeredActionBuff : BuffAsset<TriggeredActionBuff, IdTriggerContext>
    {
        public enum Mode
        {
            EveryTime,
            EveryXTimes
        }

        public string id;
        public Mode mode;

        [ShowIf(nameof(mode), Mode.EveryXTimes)]
        public int Count;

        [SerializeReference]
        public ITriggeredAction action;

        protected override BuffInstance<TriggeredActionBuff, IdTriggerContext> BuildInstance(DiContainer container)
        {
            return new Instance();
        }
        public class Instance : BuffInstance<TriggeredActionBuff, IdTriggerContext>
        {
            public int count;
            private BlackboardComponent blackboard;

            protected override void Init()
            {
                blackboard = target.GetComponent<BlackboardComponent>();
            }

            protected override void OnActivate()
            {
                target.Register(Preset.id, OnTriggered);
            }


            protected override void OnDeactivate()
            {
                target.Remove(Preset.id, OnTriggered);
            }
            private void OnTriggered()
            {
                Preset.action.Fire(blackboard);
            }

        }
    }
}
