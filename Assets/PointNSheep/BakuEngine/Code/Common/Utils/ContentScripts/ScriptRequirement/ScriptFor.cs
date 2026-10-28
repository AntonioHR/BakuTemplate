using System;
using TriInspector;
using UnityEngine;

namespace PointNSheep.BakuEngine.Utils
{
    public enum ProviderType { FromHierarchy, ByScript, ByInspector, BySource}
    public abstract class ScriptFor<T> : MonoBehaviour
    {

        public T Target { get; protected set; }

        public ProviderType provider;
        public bool disableIfMissing = false;

        [ShowIf(nameof(IsByInspector))]
        public T inspectorRef;

        private void Awake()
        {
            if (provider != ProviderType.ByScript)
            {
                if (TryFind(out var result))
                {
                    Init(result);
                }
                else if(disableIfMissing)
                {
                    Debug.LogWarning($"Missing {typeof(T).Name} for {GetType().Name}, disabling the script", this);
                    enabled = false;
                }
                else
                {
                    Debug.LogError($"Missing {typeof(T).Name} for {GetType().Name}", this);
                }
            }
        }

        protected bool TryFind(out  T target)
        {
            target = default;
            if(provider == ProviderType.ByInspector)
            {
                target = inspectorRef;
                return true;
            } else if(provider == ProviderType.FromHierarchy)
            {
                target = GetComponentInParent<T>();
                return target != null;
            }  else if(provider == ProviderType.BySource)
            {
                var source = GetComponentInParent<ISource<T>>();
                if (source != null)
                {
                    target = source.GetTarget();
                    return target != null;
                }
            }

            return target!= null;
        }

        public void Init(T target)
        {
            Debug.Assert(this.Target == null, this);
            this.Target = target;
            Debug.Assert(this.Target != null, this);

            OnInit();
        }

        protected abstract void OnInit();
        private bool IsByInspector=> provider == ProviderType.ByInspector;

    }
}
