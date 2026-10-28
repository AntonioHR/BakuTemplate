using PointNSheep.BakuEngine.CharacterControls;
using PointNSheep.BakuEngine.CharacterControls.Core;
using UnityEngine;

namespace PointNSheep.BakuEngine.Combat.CombatStats
{
    public class StaminaCost : IActionCost {
        public string blackboardId = "stamina";
        private float staminaCost;

        public StaminaCost(float staminaCost)
        {
            this.staminaCost = staminaCost;
        }

        public bool CanCollect(ActionContext context) {
            return GetStamina(context)?.CanSpend(staminaCost) ?? false;
        }

        public void Collect(ActionContext context)
        {
            bool success = GetStamina(context)?.TrySpend(staminaCost)?? false;
            UnityEngine.Debug.Assert(success);
        }
        private Stamina GetStamina(ActionContext context) {
            if(!context.blackboard.TryGetValue(blackboardId, out var result))
            {
                Debug.LogError($"Blackboard doesn't have a Stamina object with id {blackboardId}");    
            } else if (result is Stamina) {
                Debug.LogError($"Blackboard contains an object of type {result.GetType()} instead of Stamina for Id  {blackboardId}");
            }
            return (Stamina) result;
        }
    }
}