using System;
using System.Collections;
using System.Collections.Generic;
using FMODUnity;
using ModestTree;
using PointNSheep.BakuEngine.Utils;
using PointNSheep.Common.Utils;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.Serialization;

namespace PointNSheep.Common.Dialogue
{
    [RequireComponent(typeof(IDialogueMover))]
    public class DialogueCharacter: DialogueObject, ISpeaker
    {
        private const string HiddenName = " ";


        public bool nameHidden = false;
        public LocalizedString nameOverride;
        public string talkAnimation = "talk";
        public string idleAnimation = "idle";
        public string walkAnimation = "walk";

        [FormerlySerializedAs("voiceEventId")]
        public EventReference voiceEvent;

        public Action<bool> IsBusyChanged;
        public event Action AnimationFinished;
        //Inspector Variables
        
        [SerializeField] private Transform mouth;
        public MonoBehaviour[] disableWhenBusy;
        public IDialogueMover mover { get; private set; }
        private IDialogueAnimator charAnimator;
        private Observable<bool> isBusy;
        private string autoName;
        private string _nameOverrideString = null; 

        public CutsceneInspectable CutsceneInspectCache { get; private set; }


        //Public Properties
        public Transform Mouth=> mouth != null? mouth : transform;
        
        public bool IsAnimating { get; private set; }
        public string LocalizedName => GetCharacterName();

        //Public Functions
        public void WarpTo(Transform target) => WarpTo(target, false);
        public void WarpTo(Transform target, bool applyZPosition) => WarpTo(target.position, applyZPosition);
        public void WarpTo(Vector3 position, bool applyZPosition = false)
        {
            mover.WarpTo(position, applyZPosition);
        }


        public void LookAt(DialogueObject dialogueObject, bool invert = false)
        {
            var direction = dialogueObject.transform.position - transform.position;
            mover.LookAtDirection(invert? -direction: direction);
        }
        
        public void LookAtDirection(Vector3 direction, bool invert = false)
        {
            mover.LookAtDirection(invert? -direction: direction);
        }
        
        public void MoveToObject(DialogueObject target, Action onComplete, float? speed, bool flip, string animation = null)
        {
            MoveToPosition(target.transform.position, onComplete, speed, flip, animation);
        }
        public void MoveToPosition(Vector3 targetPosition, Action onComplete, float? speed, bool flip, string animation = null)
        {
            Debug.AssertFormat(mover != null, gameObject, "The Dialogue Character {0} has no mover script in it", Id);
            mover.MoveTo(targetPosition, (_)=>onComplete?.Invoke(), speed, flip, animation);
        }
        public void Animate(string id, bool looped, bool stay, Action onComplete)
        { 
            //Debug.Assert(!IsAnimating);
            IsAnimating = true;
            Debug.AssertFormat(charAnimator != null, gameObject, "The Dialogue Character {0} has no char animator or animation controller script in it", this.Id);
            charAnimator.Play(id, looped, ()=>
            {
                if (!looped)
                {
                    AnimationFinished?.Invoke();
                    if (!stay)
                    {
                        IsAnimating = false;
                        ResetToIdle();
                    }

                    onComplete?.Invoke();
                }
            });

        }

        public void Emote(string id)
        {
            Animate(id, false, false, null);
        }

        public void SetNameOverride(string name)
        {
            // nameOverride = name;
            nameHidden = false;
        }
        public void SetNameHidden(bool hidden)
        {
            nameHidden = hidden;
        }

        //Unity Messages
        protected override void OnAwake()
        {
            mover = GetComponent<IDialogueMover>();
            charAnimator = GetComponent<IDialogueAnimator>();
            CutsceneInspectCache = GetComponentInChildren<CutsceneInspectable>(includeInactive: true);
            isBusy = new Observable<bool>(false, OnBusyChanged);
            autoName = Id;
            if (autoName.Contains('_'))
                autoName = autoName.Substring(autoName.LastIndexOf('_') + 1);
        }

        protected override void OnStart()
        {
            if(!nameOverride.IsEmpty)
                _nameOverrideString = nameOverride.GetLocalizedString();
        }


        public void OnTalkingStart()
        {
            if(!IsAnimating && !mover.IsMoving && !string.IsNullOrEmpty(talkAnimation))
            {
                charAnimator?.Play(talkAnimation, true, ()=> { });
            }
        }

        public void OnTalkingFinished()
        {
            if (!IsAnimating && !mover.IsMoving && 
                    !string.IsNullOrEmpty(talkAnimation) && !string.IsNullOrEmpty(idleAnimation))
            {
                if(!string.IsNullOrEmpty(idleAnimation))
                    charAnimator?.Play(idleAnimation, true, () => { });
            }
        }
        public void ResetToIdle()
        {
            if (!string.IsNullOrEmpty(idleAnimation))
            {
                IsAnimating = false;
                charAnimator.Play(idleAnimation, true, () => { });
            }
        }

        public void SetBusy(bool value)
        {
            isBusy.Value = value;
        }

        #region Private Functions

        private void OnBusyChanged(bool _, bool newValue)
        {
            foreach (var item in disableWhenBusy)
            {
                item.enabled = !newValue;
            }
            IsBusyChanged?.Invoke(newValue);
        }

        private string GetCharacterName()
        {
            if (nameHidden)
                return HiddenName;

            return _nameOverrideString ?? Id;
        }
        #endregion

        #region Private Properties
        #endregion

        #region Private Variables
        #endregion

    }
}