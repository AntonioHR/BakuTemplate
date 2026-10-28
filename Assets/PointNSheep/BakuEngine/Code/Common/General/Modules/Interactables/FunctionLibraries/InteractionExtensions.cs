using UnityEngine;

namespace PointNSheep.BakuEngine.Interactables
{
    public static class InteractionExtensions
    {
        public static T GetComponentOrOwner<T>(this Component me)
        {
            return GetComponentOrOwner<T>(me.gameObject);
        }
        public static T GetComponentOrOwner<T>(this GameObject me)
        {
            var target = me.GetComponent<T>();

            if (target == null)
            {
                var proxy = me.GetComponent<IProxyFor<T>>();
                if (proxy != null)
                    target = proxy.Owner;
            }

            return target;
        }
    }
}
