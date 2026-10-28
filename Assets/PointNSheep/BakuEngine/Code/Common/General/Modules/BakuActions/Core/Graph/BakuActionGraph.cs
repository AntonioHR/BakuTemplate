using System;
using System.Linq;
using PointNSheep.BakuEngine.Animation;
using PointNSheep.BakuEngine.IdSets;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using UnityEngine;
using XNode;

namespace PointNSheep.BakuEngine.BakuActions {
    [CreateAssetMenu(fileName = Paths.Actions+"Action Graph")]
    public class BakuActionGraph : NodeGraph, IIdSetSource {
        public AnimationSetup animationsRef;
        private BakuActionNode[] actions;
        private string[] animationIds;

        private void OnEnable() {
            actions = nodes.OfType<BakuActionNode>().ToArray();
            RefreshAnimationRefs();
        }
        public BakuActionNode GetDefaultAction() {
            return actions.WithMaxValue(a => a.position.y);
        }

        [Button]
        public void RefreshAnimationRefs() {
            if (animationsRef != null)
                animationIds = animationsRef.entries.Select(e=>e.id).ToArray();
            else
                animationIds = Array.Empty<string>();
        }
        
        string[] IIdSetSource.GetIds()
        {
            return animationIds;
        }
    }

}
