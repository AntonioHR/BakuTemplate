using System;
using System.Collections;
using System.Collections.Generic;
using CleverCrow.Fluid.BTs.Tasks.Actions;
using PointNSheep.BakuEngine.Wait;
using UnityEngine;

namespace PointNSheep.Common.Dialogue
{
    public class DialogueAnimationControllerAnimator: MonoBehaviour, IDialogueAnimator
    {
        public string idleAnimationId = "idle";
        private Animator _animationController;

        public void ResetToIdle()
        {
            _animationController.Play(idleAnimationId);
        }

        public void Play(string id, bool looped, Action onComplete)
        {
            if(looped)
                Debug.LogWarning("This animator doesn't allow for forced looped playback");
            int hash = Animator.StringToHash(id);
            Debug.AssertFormat(_animationController.HasState(0, hash), "No State found with id {0}", id);

            _animationController.Play(id);

            if (onComplete != null)
            {
                CoroutineWait.OneFrameThenDo(() =>
                {
                    var clip = _animationController.GetCurrentAnimatorClipInfo(0);
                    var state = _animationController.GetCurrentAnimatorStateInfo(0);
                    float length = _animationController.GetCurrentAnimatorClipInfo(0)[0].clip.length / state.speed;
                    CoroutineWait.ForSecondsThenDo(length, onComplete, this);
                }, this);
            }
        } 
        //Unity Messages
        private void Awake()
        {
            _animationController = GetComponent<Animator>();
        }
    }
}