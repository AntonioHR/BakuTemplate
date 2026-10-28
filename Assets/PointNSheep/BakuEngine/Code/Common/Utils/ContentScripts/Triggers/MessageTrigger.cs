using PointNSheep.BakuEngine.FloatingMessage;
using TriInspector;
using UnityEngine;
using UnityEngine.Events;
using Zenject;

namespace PointNSheep.BakuEngine.Utils
{
    public class MessageTrigger : BakuTriggerBase {
        public string msg;
        public bool global = true;
        [HideIf(nameof(global))]
        public Transform target;
        protected override void OnTriggered()
        {
            //TODO review this and think about what to do to baku triggers
            var floatingMessageService = ProjectContext.Instance.Container.Resolve<FloatingMessageManager>();
            if(global)
                floatingMessageService.SpawnGlobalMessage(msg);
            else {
                floatingMessageService.SpawnMessage(msg, target != null ? target : transform);
            }
        }
    }
}