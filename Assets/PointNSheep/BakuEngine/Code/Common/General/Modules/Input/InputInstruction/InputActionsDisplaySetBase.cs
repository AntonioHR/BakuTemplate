using System.Collections.Generic;
using UnityEngine;

namespace PointNSheep.BakuEngine.Input
{
    public abstract class InputActionsDisplaySetBase : ScriptableObject
    {
        public InputActionsDisplaySetBase fallbackSet;
        protected abstract bool TryPerformSetup(InputInstructionElement element);

        public void Setup(InputInstructionElement element)
        {
            bool performed = TryPerformSetup(element);
            if (performed) return;
            
            if (fallbackSet == null)
            {
                throw new KeyNotFoundException($"No action found for {element}");
            }
            else
            {
                fallbackSet.Setup(element);
            }
        }
    }
}