using System;
using System.Collections.Generic;
using UnityEngine;

namespace PointNSheep.BakuEngine.IdTriggers
{
    public class IdTriggerContext : MonoBehaviour
    {
        private Dictionary<string, List<Action>> actionTriggers = new Dictionary<string, List<Action>>();
        private Dictionary<string, List<Action<string>>> idActionTriggers = new Dictionary<string, List<Action<String>>>();

        public void Register(string id, Action action)
        {
            BuildRegularIfEmpty(id);

            actionTriggers[id].Add(action);
        }
        public void Register(string id, Action<string> action)
        {
            BuildIdIfEmpty(id);

            idActionTriggers[id].Add(action);
        }
        public void Register(string id, IdTriggerBase trigger)
        {
            BuildRegularIfEmpty(id);

            actionTriggers[id].Add(trigger.Fire);
        }
        public void Remove(string id, IdTriggerBase trigger)
        {
            Debug.Assert(actionTriggers.ContainsKey(id));
            actionTriggers[id].Remove(trigger.Fire);
        }
        public void Remove(string id, Action action)
        {
            BuildRegularIfEmpty(id);

            actionTriggers[id].Remove(action);
        }
        public void Remove(string id, Action<string> action)
        {
            BuildRegularIfEmpty(id);

            idActionTriggers[id].Remove(action);
        }
        public void FireTrigger(string id)
        {
            BuildRegularIfEmpty(id);
            BuildIdIfEmpty(id);
            if (actionTriggers[id].Count == 0 && idActionTriggers[id].Count == 0)
            {
                Debug.LogWarning($"No Triggers for Id {id}");
            }
            foreach (var t in actionTriggers[id])
            {
                t.Invoke();
            }
            foreach (var t in idActionTriggers[id])
            {
                t.Invoke(id);
            }
        }

        private void BuildRegularIfEmpty(string id)
        {
            if(!actionTriggers.ContainsKey(id))
            {
                actionTriggers.Add(id, new List<Action>());
            }
        }
        private void BuildIdIfEmpty(string id)
        {
            if (!idActionTriggers.ContainsKey(id))
            {
                idActionTriggers.Add(id, new List<Action<string>>());
            }
        }
    }
}