using System.Linq;
using UnityEngine;

namespace PointNSheep.BakuEngine.Core
{
    public abstract class ConfigurableSingleton<TSingleton, TConfig> : MonoSingleton<TSingleton>
        where TSingleton : MonoSingleton<TSingleton>
        where TConfig : ScriptableObject
    {
        protected TConfig config { get; private set; }

        protected void Awake()
        {
            var config = Resources.LoadAll<TConfig>("SingletonConfigs").First();
            Debug.Assert(config != null);
            this.config = config;
            OnAwake();
        }

        protected virtual void OnAwake()
        {
        }
    }
}