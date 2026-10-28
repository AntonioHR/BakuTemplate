using System;
using System.Collections;
using System.Collections.Generic;
using PointNSheep.BakuEngine.Animation;
using UnityEngine;

namespace PointNSheep.Common.Dialogue
{
    public class DialogueCallbackAnimator: MonoBehaviour, IDialogueAnimator
    {        
        public string idleAnimationId = "idle";
        private CallbackAnimationPlayer _animationController;

        public void ResetToIdle()
        {
            if(!string.IsNullOrEmpty(idleAnimationId))
                _animationController.PlayLooped(idleAnimationId);
        }

        public void Play(string id, bool looped, Action onComplete)
        {
            if(looped)
                _animationController.PlayLooped(id, onComplete);
            else
                _animationController.PlayOnce(id, onComplete);

        }
        //Unity Messages
        private void Awake()
        {
            _animationController = GetComponent<CallbackAnimationPlayer>();
        }
    }
}