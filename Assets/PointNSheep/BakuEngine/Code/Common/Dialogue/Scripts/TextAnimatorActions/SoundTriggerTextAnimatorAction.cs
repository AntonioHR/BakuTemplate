using System;
using System.Collections;
using Febucci.UI.Actions;
using Febucci.UI.Core.Parsing;
using Febucci.UI.Core;
using PointNSheep.BakuEngine.Audio.Core;
using UnityEngine;

namespace PointNSheep.Common.Dialogue
{
    [CreateAssetMenu(menuName = "Bloodless/Dialogue/TextActions/Sound Trigger")]
    public class SoundTriggerTextAnimatorAction : ActionScriptableBase
    {
        public override IEnumerator DoAction(ActionMarker action, TypewriterCore typewriter, TypingInfo typingInfo)
        {
            var id = action.parameters[0];

            string charId = action.parameters.Length >= 2 ? action.parameters[1] : null;


            if (string.IsNullOrEmpty(charId))
                SFXHelper.PlaySound(id);
            else
            {
                //TODO adapt to use position
                throw new NotImplementedException();
                // SFXHelper.PlaySound(id, DialogueManager.Instance.GetCharacter(charId).Mouth.position);
            }

            yield return null;

        }
    }
}
