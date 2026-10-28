using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Playables;
using Yarn.Unity;
using System.Collections;
using DG.Tweening;
using PointNSheep.BakuEngine.Audio.Core;
using PointNSheep.BakuEngine.Debugging;
using PointNSheep.BakuEngine.IdTriggers;
using PointNSheep.BakuEngine.Utils;
using PointNSheep.Common.Utils;

namespace PointNSheep.Common.Dialogue
{

    public static partial class DialogueCommands
    {
        // [YarnCommand("set_name")]
        // public static void SetCharacterName(string id, string name)
        // {
        //     var obj = _GetDialogueObject(id);
        //     var character = (obj as DialogueCharacter);
        //     if (character != null)
        //     {
        //         character.SetNameOverride(name);
        //     }
        // }

        [YarnCommand("set_name_hidden")]
        public static void SetCharacterName(string id, bool value)
        {
            var obj = _GetDialogueObject(id);
            var character = (obj as DialogueCharacter);
            if (character != null)
            {
                character.SetNameHidden(value);
            }
        }



        //Sfx
        [YarnCommand("play_sfx")]
        public static void PlaySoundEffect(string id, string character = "")
        {
            if(string.IsNullOrEmpty(character))
                SFXHelper.PlaySound(id);
            else
                SFXHelper.PlaySound(id, _GetCharacter(character).Mouth.position);

        }


        //Animations
        [YarnCommand("animate_free")]
        public static void AnimateFree(string charId, string animation, string p1 = "", string p2 = "")
        {
            string[] parameters = new string[] { p1, p2 };

            bool loop = parameters.Any(s => s == "-l" || s == "-loop");
            bool stay = parameters.Any(s => s == "-s" || s == "-stay");
            _GetCharacter(charId).Animate(animation, loop, stay, null);
        }
        [YarnCommand("animation_reset")]
        public static void AnimationReset(string id)
        {
            _GetCharacter(id).ResetToIdle();
        }
        [YarnCommand("animate")]
        public static IEnumerator Animate(string charId, string animation, string p1 = "", string p2 = "")
        {
            bool finished = false;

            string[] parameters = new string[] { p1, p2 };

            bool loop = parameters.Any(s => s == "-l" || s == "-loop");
            bool stay = parameters.Any(s => s == "-s" || s == "-stay");
            _GetCharacter(charId).Animate(animation, loop, stay, () => finished = true);
            yield return new WaitUntil(() => finished);
        }
        [YarnCommand("look_at")]
        public static void LookCharacter(string id, string target)
        {
            _GetCharacter(id).LookAt(_GetDialogueObject(target));
        }
        [YarnCommand("look_at_direction")]
        public static void LookCharacter(string id, float x, float y)
        {
            _GetCharacter(id).LookAtDirection(new Vector2(x, y));
        }
        [YarnCommand("look_away")]
        public static void LookAwayCharacter(string id, string target)
        {
            _GetCharacter(id).LookAt(_GetDialogueObject(target), invert: true);
        }
        
        [YarnCommand("look_left")]
        public static void LookLeft(string id)
        {
            _GetCharacter(id).LookAtDirection(Vector2.left);
        }
        [YarnCommand("look_right")]
        public static void LookRight(string id)
        {
            _GetCharacter(id).LookAtDirection(Vector2.right);
        }
        
        
        //Sprite FX

        [YarnCommand("fade_out_sprite")]
        public static IEnumerator FadeOutSprite(string targetID, float time = .5f, bool allChildren = false, string p1 = "")
        {
            bool disable = p1 == "-disable";
            yield return FadeSprite(targetID, 1, 0, time, allChildren, disable).WaitForCompletion();
        }
        [YarnCommand("fade_in_sprite")]
        public static IEnumerator FadeInSprite(string targetID, float time = 1, bool allChildren = false)
        {
            yield return FadeSprite(targetID, 0, 1, time, allChildren).WaitForCompletion();
        }
        [YarnCommand("fade_out_sprite_free")]
        public static void FadeOutSpriteNonInterrupting(string targetID, float time = .5f, bool allChildren = false, string p1 = "")
        {
            bool disable = p1 == "-disable";
            FadeSprite(targetID, 1, 0, time, allChildren).WaitForCompletion();
        }
        [YarnCommand("fade_in_sprite_free")]
        public static void FadeInSpriteNonInterrupting(string targetID, float time = 1, bool allChildren = false)
        {
            FadeSprite(targetID, 0, 1, time, allChildren).WaitForCompletion();
        }
        
        [YarnCommand("fade_out_disable_sprite")]
        public static IEnumerator FadeOutDisableSprite(string targetID, float time = .5f, bool allChildren = false)
        {
            yield return FadeSprite(targetID, 1, 0, time, allChildren, disable:true).WaitForCompletion();
        }
        [YarnCommand("fade_out_disable_sprite_free")]
        public static void FadeOutDisableSpriteNonInterrupting(string targetID, float time = .5f, bool allChildren = false)
        {
            FadeSprite(targetID, 1, 0, time, allChildren, disable:true).WaitForCompletion();
        }
        
        
        [YarnCommand("shrink_hide")]
        public static async Task ShrinkHide(string targetID, float time = .5f)
        {
            var obj = _GetDialogueObject(targetID);
            await obj.transform.DOScale(Vector3.zero, time).AsyncWaitForCompletion();
        }
        [YarnCommand("shrink_hide_instant")]
        public static void ShrinkHideInstant(string targetID)
        {
            var obj = _GetDialogueObject(targetID);
            obj.transform.localScale = Vector3.zero;
        }
        [YarnCommand("shrink_show")]
        public static async Task ShrinkShow(string targetID, float time = .5f)
        {
            var obj = _GetDialogueObject(targetID);
            await obj.transform.DOScale(Vector3.one, time).AsyncWaitForCompletion();
        }
        [YarnCommand("shrink_show_instant")]
        public static void ShrinkShowInstant(string targetID)
        {
            var obj = _GetDialogueObject(targetID);
            obj.transform.localScale = Vector3.one;
        }

        private static Tween FadeSprite(string targetID, float from, float to, float time, bool allChildren, bool disable = false) {
            var dialogueObject = _GetDialogueObject(targetID);
            IEnumerable<SpriteRenderer> spriteRenderers;
            if (!allChildren)
                spriteRenderers = new[] { dialogueObject.GetComponentInChildren<SpriteRenderer>() };
            else
                spriteRenderers = dialogueObject.GetComponentsInChildren<SpriteRenderer>();

            var seq = DOTween.Sequence();

            foreach (var rend in spriteRenderers)
            {
                seq.Join(rend.DOFade(to, time).From(from));
            }

            if (disable) {
                seq.AppendCallback(() => dialogueObject.gameObject.SetActive(false));
            }

            return seq;
        }
        


        //Mono Toggles

        [YarnCommand("baku_toggle")]
        public static void SetBakuToggleActivation(string targetID, bool value) {
            var toggle = _GetDialogueObject(targetID).GetComponentInChildren<BakuToggleBase>();
            toggle.SetState(value);
        }

        [YarnCommand("baku_toggle_all")]
        public static void SetBakuToggleActivationMultiple(string targetID, bool value) {
            var toggles = _GetDialogueObject(targetID).GetComponentsInChildren<BakuToggleBase>();
            foreach (var t in toggles) {
                t.SetState(value);   
            }
        }


        public static string GetClosestObjectId(string charId, string id1, string id2)
        {
            var d1 = GetDistance(charId, id1);
            var d2 = GetDistance(charId, id2);

            return d1 < d2 ? id1 : id2;
        }
        
        [YarnCommand("move_object")]
        public static IEnumerator MoveObject(string objectId, string targetId, float speed)
        {

            bool finished = false;
            var obj = _GetDialogueObject(objectId);
            var target = _GetDialogueObject(targetId);
            var tween = obj.transform.DOMove(target.transform.position, speed).SetSpeedBased().SetEase(Ease.Linear);
            yield return tween.WaitForCompletion();
        }
        
        
        [YarnCommand("move_object_free")]
        public static void MoveObjectNonInterrupting(string objectId, string targetId, float speed)
        {

            bool finished = false;
            var obj = _GetDialogueObject(objectId);
            var target = _GetDialogueObject(targetId);
            var tween = obj.transform.DOMove(target.transform.position, speed).SetSpeedBased().SetEase(Ease.Linear);
            // yield return tween.WaitForCompletion();
        }

        [YarnCommand("warp")]
        public static void WarpCharacter(string id, string target, string p1 = "")
        {
            string[] parameters = new string[] { p1 };
            bool applyZ = parameters.Any(s => s == "-applyZ" || s == "-z");
            
            
            var obj = _GetDialogueObject(id);
            var targetPos = _GetDialogueObject(target).transform.position;
                
            var mover = (obj as DialogueCharacter)?.mover;
            if (mover != null)
            {
                mover.WarpTo(targetPos, applyZ);
            }
            else
            {
                if (!applyZ)
                    targetPos.z = obj.transform.position.z;
                obj.transform.position = targetPos;
            }
            
        }
        [YarnCommand("wait_frame")]
        public static IEnumerator WaitOneFrame()
        {
            yield return null;
        }
        [YarnCommand("wait_move")]
        public static IEnumerator WaitMovement(string id)
        {
            bool finished = false;
            var character = _GetCharacter(id);
            PnSDebugging.Assert(character.mover != null, $"Character {character.Id} doesn't have a mover", character);

            bool waited = character.mover.IsMoving;
            yield return new WaitUntil(()=>!character.mover.IsMoving);
            
            //Wait an extra frame if was moving so animation doesn't break
            if(waited)
                yield return null;

        }
        [YarnCommand("wait_move_object")]
        public static IEnumerator WaitObjectMovement(string id)
        {
            var obj = _GetDialogueObject(id);
            // Debug.Assert(obj.mover != null, $"Character {obj.Id} doesn't have a mover");
            yield return new WaitUntil(()=>!DOTween.IsTweening(obj.transform));
        }


        //Objects and Events
        [YarnCommand("disable")]
        public static void DisableObject(string id)
        {
            _GetDialogueObject(id).SetToggle(false);
        }
        [YarnCommand("enable")]
        public static void EnableObject(string id)
        {
            Debug.Log($"Yarn: enable {id}");
            _GetDialogueObject(id).SetToggle(true);
        }

        [YarnCommand("event")]
        public static void FireEvent(string id)
        {
            _GetDialogueObject(id).Fire();
        }
        [YarnCommand("event_wait")]
        public static IEnumerator FireEventAndWait(string id)
        {
            bool finished = false;
            _GetDialogueObject(id).Fire( () => finished = true);
            yield return new WaitUntil(() => finished);
        }
        [YarnCommand("event_local")]
        public static void FireLocalEvent(string charID, string eventID)
        {
            var obj = _GetDialogueObject(charID);
            var trigger = obj.GetComponent<IdTriggerContext>();

            trigger.FireTrigger(eventID);
        }

        [YarnCommand("char_busy")]
        public static void SetCharBusy(string id, bool value = true)
        {
            _GetCharacter(id).SetBusy(value);
        }
        [YarnCommand("flip_object")]
        public static void FlipObject(string id)
        {
            var transform =_GetDialogueObject(id).transform;
            transform.localScale = transform.localScale.FlipX();
        }
    }
}
