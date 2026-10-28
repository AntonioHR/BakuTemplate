using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PointNSheep.BakuEngine.Utils
{
    public static class CollectionExtensions
    {
        public static T WithMinValue<T>(this IEnumerable<T> collection, Func<T, float> func, bool defaultIfEmpty = true)
        {
            return collection.WithMaxValue(func, true, defaultIfEmpty);
        }

        public static T WithMaxValue<T>(this IEnumerable<T> collection, Func<T, float> func, bool defaultIfEmpty = true)
        {
            return collection.WithMaxValue(func, false, defaultIfEmpty);
        }

        private static T WithMaxValue<T>(this IEnumerable<T> collection, Func<T, float> func, bool invert,
            bool defaultIfEmpty)
        {
            IEnumerable<T> enumerable = collection as T[] ?? collection.ToArray();
            Debug.Assert(enumerable.Any() || defaultIfEmpty);
            if (!enumerable.Any() && defaultIfEmpty)
                return default;

            //Initialize with First Item
            var maxVal = func(enumerable.First());
            var maxItem = enumerable.First();

            foreach (var item in enumerable.Skip(1))
            {
                var val = func(item);
                if (invert)
                {
                    if (val < maxVal)
                    {
                        maxVal = val;
                        maxItem = item;
                    }
                }
                else
                {
                    if (val > maxVal)
                    {
                        maxVal = val;
                        maxItem = item;
                    }
                }
            }

            return maxItem;
        }


        public static T GetRandomItem<T>(this T[] array)
        {
            return array[UnityEngine.Random.Range(0, array.Length)];
        }
        public static T GetRandomItem<T>(this List<T> list, bool removeFromList = false) {
            int index = UnityEngine.Random.Range(0, list.Count);
            var result = list[index];
            if(removeFromList)
                list.RemoveAt(index);
            return result;
        }
        
        public static void Shuffle<T>(this T[] toShuffle)
        {
            // Knuth shuffle algorithm :: courtesy of Wikipedia :)
            for (int t = 0; t < toShuffle.Length; t++ )
            {
                T tmp = toShuffle[t];
                int r = UnityEngine.Random.Range(t, toShuffle.Length);
                toShuffle[t] = toShuffle[r];
                toShuffle[r] = tmp;
            }
        }

        public static int? FindIndex<T>(this IEnumerable<T> collection, Func<T, bool> predicate)
        {
            return collection.Select((item, index) => new {item, index}).FirstOrDefault(i => predicate(i.item))?.index;
        }
        #region Distance Helpers

        public static Vector3 GetClosestTo(this IEnumerable<Vector3> collection, Vector3 target)
        {
            return collection.WithMinValue(e => Vector3.Distance(e, target));
        }

        public static Vector3 GetFurthestFrom(this IEnumerable<Vector3> collection, Vector3 target)
        {
            return collection.WithMaxValue(e => Vector3.Distance(e, target));
        }

        public static Transform GetClosestTo(this IEnumerable<Transform> collection, Transform target)
        {
            return collection.WithMinValue(e => Vector3.Distance(e.position, target.position));
        }

        public static Transform GetFurthestFrom(this IEnumerable<Transform> collection, Transform target)
        {
            return collection.WithMaxValue(e => Vector3.Distance(e.position, target.position));
        }

        public static Transform GetClosestTo(this IEnumerable<Transform> collection, Vector3 point)
        {
            return collection.WithMinValue(e => Vector3.Distance(e.position, point));
        }

        public static Transform GetFurthestFrom(this IEnumerable<Transform> collection, Vector3 point)
        {
            return collection.WithMaxValue(e => Vector3.Distance(e.position, point));
        }

        #endregion
    }
}