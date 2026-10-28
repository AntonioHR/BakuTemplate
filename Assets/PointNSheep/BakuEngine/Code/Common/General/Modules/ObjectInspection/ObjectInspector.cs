using System;
using System.Linq;
using PointNSheep.BakuEngine.Interactables;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.ObjectInspection
{
    public class ObjectInspector: ObjectCheck<Inspectable>
    {
        public bool IsInspecting => callback != null;
        public bool CanInspect => !disableInspect && !IsInspecting && InTouch.Any(i=>i.CanBeInspected);
        public Inspectable Target {get; private set;}

        //Inspector Variables

        //Public Properties
        public bool disableInspect { get; set; }

        //Public Functions
        public void Inspect(Action callback)
        {
            Debug.Assert(InTouch.Any(), "Has Nothing to Inspect", this);
            Debug.Assert(!IsInspecting);
            this.callback = callback;
            current = GetClosestWhere(i=>i.CanBeInspected);
            current.Inspect(this, OnInspectFinished);
        }


        //Overrides
        public override void OnAwake()
        {
        }

        //Unity Messages
        private void Start()
        {
            started = true;
        }
        private void OnEnable()
        {
            if(started)
                CheckForTargetChange();
        }
        private void OnDisable()
        {
            if (Target != null)
                OnTargetChanged(Target, null);
        }

        protected override void OnTriggered(Inspectable obj)
        {
        }
        private void Update()
        {
            CheckForTargetChange();
        }

        #region Private Functions
        

        private void CheckForTargetChange()
        {
            Inspectable curr = Target;
            Inspectable next = CanInspect? GetClosestWhere(t=>t.CanBeInspected) : null;
            if (next != curr)
            {
                Target = next;
                OnTargetChanged(curr, next);
            }
        }

        private void OnTargetChanged(Inspectable from, Inspectable to)
        {
            from?.OnNotTargetedBy(this);
            to?.OnTargetedBy(this);
        }
        private void OnInspectFinished()
        {
            var temp  = callback;
            callback = null;
            current = null;
            temp.Invoke();
        }
        #endregion
        
        #region Private Variables
        private Action callback;
        private Inspectable current;
        private bool started;
        #endregion
    }
}