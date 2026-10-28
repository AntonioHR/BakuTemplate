using System;
using System.Linq;
using TriInspector;
using UnityEngine;

namespace PointNSheep.BakuEngine.Utils
{
    public class ActivationToggle : BakuToggleBase
    {
        public enum Mode{ Self, Children, Override }

        public Mode mode;
        [ShowIf(nameof(mode), Mode.Override)]
        public GameObject[] objects;

        private GameObject[] targets;
        
        
        public GameObject[] invertedObjects;

        protected override void Init(bool state)
        {
            targets = GetTargets();
        }

        private GameObject[] GetTargets()
        {
            return mode switch
            {
                Mode.Self => new [] {gameObject},
                Mode.Children => transform.GetDirectChildren().Select(c=>c.gameObject).ToArray(),
                Mode.Override => objects,
                _ => throw new ArgumentOutOfRangeException()
            };
        }

        protected override void Refresh(bool value)
        {
            foreach (GameObject target in targets)
            {
                target.SetActive(value);
            }

            if (invertedObjects != null)
            {
                foreach (GameObject target in invertedObjects)
                {
                    target.SetActive(!value);
                }
            }
        }
    }
}