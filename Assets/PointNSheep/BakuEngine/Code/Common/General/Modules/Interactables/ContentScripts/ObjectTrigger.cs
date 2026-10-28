using System.Linq;
using UnityEngine;

namespace PointNSheep.BakuEngine.Interactables
{
    [RequireComponent(typeof(Collider2D))]
    public abstract class ObjectTrigger<T> : MonoBehaviour
    {
        [SerializeField]
        public bool repeatable = true;

        private bool triggered;

        private void Awake()
        {
            Debug.Assert(gameObject.GetComponentsInChildren<Collider2D>().Any(x=>x.isTrigger));
            OnAwake();
        }

        protected virtual void OnAwake()
        {
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if(!repeatable && triggered)
                return;
            PreTriggerCheck(other, out bool cancel);
            if (cancel) {
                return;
            }

            var target = other.GetComponent<T>();

            if(target == null)
            {
                var proxy = other.GetComponent<IProxyFor<T>>();
                if (proxy != null)
                    target = proxy.Owner;
            }

            if(target != null)
            {
                triggered = true;
                OnTriggered(target);
            }
        }
        protected virtual void PreTriggerCheck(Collider2D other, out bool cancel) {
            cancel = false;
        }

        private void OnTriggerExit2D(Collider2D other)
        {

            var target = other.GetComponent<T>();

            if(target == null)
            {
                var proxy = other.GetComponent<IProxyFor<T>>();
                if (proxy != null)
                    target = proxy.Owner;
            }

            if(target != null)
            {
                OnExit(target);
            }
        }

        protected virtual void OnExit(T target) { }

        protected abstract void OnTriggered(T hitObject);

        public void Reset()
        {
            triggered = false;
        }
    }
}
