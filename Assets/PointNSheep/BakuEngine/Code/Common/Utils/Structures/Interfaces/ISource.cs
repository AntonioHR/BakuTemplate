using System;
using System.Linq;
using UnityEngine;
using Object = System.Object;

namespace PointNSheep.BakuEngine.Utils {
    public interface ISource <out T> {
        public T GetTarget();
    }

    [Serializable]
    public class SimpleRandomizer<T> : ISource<T> {
        public T[] options;
        public T GetTarget() {
            return options.GetRandomItem();
        }
    }
    
    [Serializable]
    public class SourcesRandomizer<T> : ISource<T> {
        [SerializeReference]
        public ISource<T>[] options;
        public T GetTarget() {
            return options.GetRandomItem().GetTarget();
        }
    }
    
    
    
    [Serializable]
    public class Selector<T> : ISource<T>{
        public Entry[] options;
        private T fallback;
        public T GetTarget() {
            foreach (var option in options) {
                if (option.check.Perform())
                    return option.target;
            }
            return fallback;
        }

        [Serializable]
        public class Entry {
            [SerializeReference]
            public IConditionCheck check;
            public T target;
        }
    }
    
    
    [Serializable]
    public class MultiSelector<T> : ISource<T>{
        public Entry[] options;
        [SerializeReference]
        private ISource<T> fallback;
        public T GetTarget() {
            foreach (var option in options) {
                if (option.check.Perform())
                    return option.target.GetTarget();
            }
            return fallback.GetTarget();
        }

        [Serializable]
        public class Entry {
            [SerializeReference]
            public IConditionCheck check;
            [SerializeReference]
            public ISource<T> target;
        }
    }
    
}
