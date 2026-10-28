using System;
using FMODUnity;
using PointNSheep.BakuEngine.IdTriggers;
using TriInspector;
using UnityEngine.Serialization;

namespace PointNSheep.Common.Dialogue.Utilities
{
    public class DialogueAnimationPresetTrigger : IdTriggerBase
    {
        private DialogueCharacter character;

        public bool dontOverrideToEmpty;
        public bool resetToIdle = false;
        
        public string talkAnimation = "talk";
        public string idleAnimation = "idle";
        public string walkAnimation = "walk";
        
        public EventReference talkEvent;
        
        
        public bool changeNameVisibility;
      [ShowIf(nameof(changeNameVisibility))]
        public bool nameHidden;

        protected override void Awake()
        {
            base.Awake();

            character = GetComponentInParent<DialogueCharacter>();
        }

        public override void OnFired()
        {
            if (dontOverrideToEmpty)
            {
                character.talkAnimation = string.IsNullOrEmpty(talkAnimation) ? character.talkAnimation : talkAnimation;
                character.idleAnimation = string.IsNullOrEmpty(idleAnimation) ? character.idleAnimation : idleAnimation;
                character.walkAnimation = string.IsNullOrEmpty(walkAnimation) ? character.walkAnimation : walkAnimation;
                character.voiceEvent = talkEvent.IsNull ? character.voiceEvent : talkEvent;
            }
            else
            {
                character.talkAnimation = talkAnimation;
                character.idleAnimation = idleAnimation;
                character.walkAnimation = walkAnimation;
                character.voiceEvent = talkEvent;
            }
            if(changeNameVisibility)
                character.SetNameHidden(nameHidden);

            if (resetToIdle)
            {
                character.ResetToIdle();
            }
        }
    }
}