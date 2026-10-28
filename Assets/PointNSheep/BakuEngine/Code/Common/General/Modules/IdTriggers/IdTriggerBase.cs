using PointNSheep.BakuEngine.Interactables;
using UnityEngine;

namespace PointNSheep.BakuEngine.IdTriggers
{
    public abstract class IdTriggerBase : MonoBehaviour
    {
        public string id;
        public IdTriggerContext contextOverride;
        private IdTriggerContext owner;
        

        // Use this for initialization
        protected virtual void Awake()
        {
            if (contextOverride != null)
                owner = contextOverride;
            else
            {
                var contextProvider = GetComponentInParent<IProxyFor<IdTriggerContext>>();
                if (contextProvider != null)
                {
                    owner = contextProvider.Owner;
                }
                else
                    owner = GetComponentInParent<IdTriggerContext>();
            }

            owner.Register(id, this);
        }

        public void Fire()
        {
            if(isActiveAndEnabled)
            {
                OnFired();
            }
        }
        public abstract void OnFired();

    }
}