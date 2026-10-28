using System;
using System.Collections.Generic;
using System.Linq;
using Oddworm.Framework;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using Unity.Cinemachine;
using UnityEngine;

namespace PointNSheep.BakuEngine.Interactables
{
    [DeclareFoldoutGroup("Trigger Area")]
    public abstract class ObjectCheck<T> : MonoBehaviour {
        [GroupNext("Trigger Area")]
        public bool useTagFilter = false;
        [ShowIf(nameof(useTagFilter))]
        [TagField]
        public string tagFilter;
        public bool debugDrawContacts; [UnGroupNext]
        private readonly HashSet<T> inTouch = new HashSet<T>();
        private readonly HashSet<T> globalTargets = new HashSet<T>();
        private readonly Dictionary<T, int> globalIgnores = new Dictionary<T, int>();
        private ReverseCheckArea[] reverseChecks;
        private Collider2D _debugMainCollider;

        public IEnumerable<T> InTouch
        {
            get
            {
                CleanupDestroyedObjects();
                return (inTouch.Union(globalTargets)).Except(globalIgnores.Keys).AsEnumerable();
            }
        }
        private IEnumerable<T> RawInTouch => inTouch.Union(globalTargets).AsEnumerable();

        public T Closest => this == null? default(T) :
            InTouch.WithMinValue(
                u => u != null? Vector3.Distance((u as Component).transform.position, transform.position) :float.PositiveInfinity);
        public T GetClosestWhere(Func<T, bool>check ) => InTouch.Where(t=>check(t)).WithMinValue(
                u => u != null? Vector3.Distance((u as Component).transform.position, transform.position) :float.PositiveInfinity);
        
        public void AddGlobalTarget(T target)
        {
            globalTargets.Add(target);
            if (!inTouch.Contains(target) && !globalIgnores.ContainsKey(target))
            {
                OnAdded(target);
            }
        }


        public void RemoveGlobalTarget(T target)
        {
            globalTargets.Remove(target);
            if (!inTouch.Contains(target) && !globalIgnores.ContainsKey(target))
                OnRemoved(target);
        }

        public void AddGlobalIgnore(T target)
        {
            if (globalIgnores.ContainsKey(target))
            {
                globalIgnores[target]++;
            }
            else
            {
                globalIgnores.Add(target, 1);
                if (inTouch.Contains(target) || globalTargets.Contains(target))
                {
                    OnRemoved(target);
                }
            }
        }


        public void RemoveGlobalIgnore(T target)
        {
            if (globalIgnores[target] > 1)
            {
                globalIgnores[target]--;
            } else
            {
                globalIgnores.Remove(target);
                if (inTouch.Contains(target) || globalTargets.Contains(target))
                    OnAdded(target);
            }
        }

        private void Awake()
        {
            reverseChecks = GetComponentsInChildren<ReverseCheckArea>().Where(c=>c.gameObject != gameObject).ToArray();
            InitializeReverseChecks();

            _debugMainCollider = GetComponentInChildren<Collider2D>();
            OnAwake();
        }

        private void InitializeReverseChecks()
        {
            foreach (var check in reverseChecks)
            {
                check.entered += EnteredReverseCheck;
                check.left += LeftReverseCheck;
            }
        }


        private void OnDestroy()
        {
            RemoveAllPingers();
        }

        public abstract void OnAwake();

        private void OnTriggerEnter2D(Collider2D other)
        {
            var target = other.GetComponentOrOwner<T>();

            if(IsValid(target))
            {
                inTouch.Add(target);
                if(debugDrawContacts)
                    DrawContactsWithMe(other);
                if(!globalTargets.Contains(target) && !globalIgnores.ContainsKey(target))
                    OnAdded(target);
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            var target = other.GetComponentOrOwner<T>();

            if (IsValid(target))
            {
                if(debugDrawContacts)
                    DrawContactExitFromMe(other);
                inTouch.Remove(target);
                if(!globalTargets.Contains(target) && !globalIgnores.ContainsKey(target))
                    OnRemoved(target);
            }
        }

        private void DrawContactsWithMe(Collider2D other)
        {
            var contacts = new List<ContactPoint2D>();
            other.GetContacts(contacts);
            Debug.Log($"Contact Enter {other.name}".WithColor(Color.dodgerBlue), other);
            foreach (var c in contacts.Where(c=>c.otherCollider == _debugMainCollider))
            {
                DbgDraw.Disc(c.point, Quaternion.identity, 0.05f, Color.dodgerBlue, 1);
            }
        }

        private void DrawContactExitFromMe(Collider2D other)
        {
            Debug.Log($"Contact Exit {other.name}".WithColor(Color.orangeRed), other);
            var point = other.ClosestPoint(transform.position);
            
            DbgDraw.Disc(point, Quaternion.identity, 0.05f, Color.orangeRed, 1);
        }


        private void LeftReverseCheck(Collider2D other)
        {
            var target = other.GetComponentOrOwner<T>();
            if (IsValid(target))
                RemoveGlobalIgnore(target);
        }

        private void EnteredReverseCheck(Collider2D other)
        {
            var target = other.GetComponentOrOwner<T>();
            if (IsValid(target))
                AddGlobalIgnore(target);
        }

        private void CleanupDestroyedObjects()
        {
            bool PredicateFn(T e)
            {
                if (object.Equals(e, null))
                    return true;
                var eb = e as MonoBehaviour;
                return (eb == null || !eb.enabled);
            }

            var toRemove = inTouch.Where(PredicateFn);

            inTouch.RemoveWhere(PredicateFn);

            foreach (var item in toRemove)
            {
                OnRemoved(item);
            }
        }


        private void OnAdded(T target)
        {
            CheckForPingerAdd(target);
            OnTriggered(target);
        }

        private void OnRemoved(T target)
        {
            CheckForPingerRemove(target);
            OnExit(target);
        }
        private void OnPingFrom(IPinger ping)
        {
            OnPingFrom((T) ping);
        }


        private void CheckForPingerAdd(T target)
        {
            IPinger ping = target as IPinger;
            if (IsValid(ping))
            {
                ping.pinged += OnPingFrom;
            }
        }
        private void CheckForPingerRemove(T target)
        {
            IPinger ping = target as IPinger;
            if (IsValid(ping))
            {
                ping.pinged -= OnPingFrom;
            }
        }


        private void RemoveAllPingers()
        {
            var inTouch = RawInTouch.ToArray();
            foreach (var item in inTouch)
            {
                CheckForPingerRemove(item);
            }
        }

        protected virtual void OnPingFrom(T target) { }

        protected virtual void OnExit(T target) { }

        protected abstract void OnTriggered(T hitter);

        public bool IsInTouchWith(T obj)
        {
            return inTouch.Contains(obj);
        }

        protected virtual bool IsValid(object obj)
        {
            if (object.Equals(obj, null))
                return false;
            var component = obj as UnityEngine.Object;
            if (component == null)
                return false;
            else if (!useTagFilter)
                return true;
            else {
                var asComponent = obj as Component;
                return asComponent!.gameObject.CompareTag(tagFilter);
            }
        }
    }
}
