using System;
using System.Linq;
using PointNSheep.BakuEngine.Animation;
using PointNSheep.BakuEngine.IdSets;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using UnityEngine;

namespace PointNSheep.BakuEngine.BakuActions {
    [CreateAssetMenu(fileName = Paths.Actions + "Action Preset")]
    public class BakuActionPresetAsset : ScriptableObject, IIdSetSource, ISource<IBakuActionPreset> {
        [HideLabel]
        [TriInspector.InlineProperty]
        public BakuActionPreset preset;
        
        
        public AnimationSetup animationsRef;
        private string[] animationIds;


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
        IBakuActionPreset ISource<IBakuActionPreset>.GetTarget() {
            return preset;
        }
    }

}
