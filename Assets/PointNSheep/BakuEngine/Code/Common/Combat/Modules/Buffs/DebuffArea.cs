
using System;
using PointNSheep.BakuEngine.Interactables;
using TriInspector;
using Unity.Cinemachine;

namespace PointNSheep.Common.Utils
{
    public class DebuffArea : ObjectCheck<BuffHolder>
    {
        public bool requireTag;
        [ShowIf(nameof(requireTag))]
        [TagField]
        public string requiredTag;

        public BuffAsset[] assets;


        //This is here so enabled check works
        public override void OnAwake()
        {
        }
        private void Start()
        {
            
        }

        protected override void OnTriggered(BuffHolder holder)
        {
            if (!enabled)
                return;
            if (CheckTag(holder))
            {
                foreach (var debuff in assets)
                {
                    holder.AddBuff(debuff);
                }
            }
        }
        protected override void OnExit(BuffHolder holder)
        {
            if (!enabled)
                return;
            if (CheckTag(holder))
            {
                foreach (var debuff in assets)
                {
                    holder.RemoveBuff(debuff, removeByInstance: true);
                }
            }
        }

        private bool CheckTag(BuffHolder holder)
        {
            if (!requireTag)
                return true;
            else
                return holder.gameObject.CompareTag(requiredTag);
        }

    }
}