using System;
using System.Collections.Generic;
using NUnit.Framework;
using TriInspector;
using UnityEngine;

namespace PointNSheep.BakuEngine.Utils
{
    [DeclareFoldoutGroup("Baku Toggle")]
    public abstract class BakuToggleBase : MonoBehaviour
    {
        [GroupNext("Baku Toggle")]
        public bool autoInit = true;
        [ShowIf("autoInit")]
        public bool startingState = true;
        public ToggleBehaviour enableBehaviour = ToggleBehaviour.None;
        public ToggleBehaviour disableBehaviour = ToggleBehaviour.None;
        public bool? State { get; private set; }

        private void Awake()
        {
            if (State == null && autoInit)
            {
                SetState(startingState);
            }
        }

        protected virtual void Init(bool state)
        {
        }

        [Button, HideInEditMode]
        public void Activate()
        {
            SetState(true);
        }

        [Button, HideInEditMode]
        public void Deactivate()
        {
            SetState(false);
        }

        public void SetState(bool value)
        {
            if (State == null)
                Init(value);
            if (State != value)
            {
                State = value;
                Refresh(value);
            }
        }

        public void InvertState()
        {
            if (State == null)
            {
                SetState(!startingState);
            }
            else
            {
                SetState(!State.Value);
            }
            
        }


        protected abstract void Refresh(bool value);

        private void OnDisable()
        {
            if(State != null)
                FireBehaviour(disableBehaviour);
        }

        private void OnEnable()
        {
            if(State != null)
                FireBehaviour(enableBehaviour);
        }

        private void FireBehaviour(ToggleBehaviour b)
        {
            switch (b)
            {
                case ToggleBehaviour.None:
                    break;
                case ToggleBehaviour.Activate:
                    Activate();
                    break;
                case ToggleBehaviour.Deactivate:
                    Deactivate();
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }

    public enum ToggleBehaviour
    {
        None,
        Activate,
        Deactivate
    }

    public static class BakuToggleExtensions
    {
        public static void RunBehaviour(this BakuToggleBase toggle, ToggleBehaviour behaviour)
        {
            switch (behaviour)
            {
                case ToggleBehaviour.None:
                    break;
                case ToggleBehaviour.Activate:
                    toggle.Activate();
                    break;
                case ToggleBehaviour.Deactivate:
                    toggle.Deactivate();
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }   
        }
        
        public static void RunBehaviourOnAll(this IEnumerable<BakuToggleBase> toggle, ToggleBehaviour behaviour)
        {
            switch (behaviour)
            {
                case ToggleBehaviour.None:
                    break;
                case ToggleBehaviour.Activate:
                    foreach (var t in toggle)
                    {
                        t.Activate();
                    }
                    break;
                case ToggleBehaviour.Deactivate:
                    foreach (var t in toggle)
                    {
                        t.Deactivate();
                    }
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }   
        }
    }
}