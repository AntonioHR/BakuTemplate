using UnityEngine;

namespace PointNSheep.BakuEngine.Guids
{
    public abstract class ScriptableObjectWithGuid : ScriptableObject
    {
        [SerializeField] private string _id;

        public string Id => _id;

        protected virtual void OnValidate()
        {
            UpdateGUID();
        }

        protected void UpdateGUID()
        {
            this.TryGetAssetGUID(ref _id);
        }
    }
}