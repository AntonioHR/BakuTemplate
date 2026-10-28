using PointNSheep.BakuEngine.BakuVars;
using PointNSheep.BakuEngine.Guids;
using TriInspector;
using UnityEngine;

namespace PointNSheep.BakuEngine.BakuVars
{
    public abstract class BakuVar : ScriptableObject
    {
        [SerializeField] private string id;
        public BlackboardScope scope = BlackboardScope.Scene;

        public string Id => id;


        public abstract object DefaultValue { get; }

        private void OnValidate()
        {
            this.TryGetAssetGUID(ref id);
        }
        public void ForceInitialized()
        {
            object a = this.GetRawValue();
        }

        // public abstract StatusCheckBase GenerateCheck();
        
        [ShowInPlayMode]
        [Button]
        private void Debug_PrintValue()
        {
            Debug.Log($"Var {name}({GetType().Name}) has Value {this.GetRawValue()}");
        }
    }
    public abstract class BakuVar<T> : BakuVar
    {
        public override object DefaultValue => default(T);
        protected T TypedValue
        {
            get => (T)this.GetRawValue();
            set => this.SetRawValue(value);
        }
    }

}