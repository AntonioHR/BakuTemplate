using System.Collections.Generic;
using System;


namespace PointNSheep.BakuEngine.Collection
{

    public class Collection<T>
    {
        protected List<T> items = new List<T>();
        

        public void Add(T item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            items.Add(item);
            OnItemAdded(item);
        }

        public bool Remove(T item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            bool removed = items.Remove(item);
            if (removed) OnItemRemoved(item);
            return removed;
        }

        protected virtual void OnItemAdded(T item) { }
        protected virtual void OnItemRemoved(T item) { }

        public IReadOnlyList<T> Items => items.AsReadOnly();
    }
}