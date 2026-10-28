using System;
using System.Collections.Generic;
using ModestTree;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using UnityEngine.Events;

namespace PointNSheep.BakuEngine.Combat.Hittables
{
    public class Hittable: MonoBehaviour {
        public event Action<Hitter> TookHit;
        public UnityEvent onAnyHitEvent;
        public Hitter.Teams team;
        public Transform centerOverride;
        
        private Observable<bool> _hasTouchChanged = Observable<bool>.Default;
        private readonly List<ContinuousHitter> _inTouch = new List<ContinuousHitter>();
        public Vector3 CenterPos => centerOverride != null ? centerOverride.position : transform.position;
        public void OnHitBy(Hitter hitter) {
            onAnyHitEvent.Invoke();
            TookHit?.Invoke(hitter);
        }
        
        public void OnContinuousTouch(ContinuousHitter continuousHitter)
        {
            bool wasEmpty = _inTouch.IsEmpty();
            _inTouch.Add(continuousHitter);
            if (wasEmpty)
            {
                _hasTouchChanged.Value = true;
            }
        }

        public void OnContinuousTouchExit(ContinuousHitter continuousHitter)
        {
            var removed = _inTouch.Remove(continuousHitter);
            if (removed && _inTouch.IsEmpty())
            {
                _hasTouchChanged.Value = false;
            }
        }
    }

}