using System;
using PointNSheep.BakuEngine.Utils;

namespace PointNSheep.BakuEngine.UI.Labels {
    [Serializable]
    public abstract class Refresher<T> : Refresher where T : class {
        public override void Refresh(object obj) {

            if (obj is ISource<T> source) {
                Refresh(source.GetTarget());
            } else {
                Refresh(obj as T);
            }
        }

        protected abstract void Refresh(T target);
    }

    [Serializable]
    public abstract class Refresher {
        public abstract void Refresh(object obj);
    }
}
