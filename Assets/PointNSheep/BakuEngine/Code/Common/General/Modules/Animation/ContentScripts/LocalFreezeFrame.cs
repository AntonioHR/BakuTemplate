using System;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using UnityEngine.Events;

namespace PointNSheep.BakuEngine.Animation
{
    public class LocalFreezeFrame : MonoBehaviour
    {
        public float freezeTime = 0.05f;
        public UnityEvent FreezeFrameUp;
        public UnityEvent FreezeFrameDown;

        Animator animator;
        private float defaultSpeed;
        private Timer timer;
        private bool frozen;
        private Action callback;

        private void Awake()
        {
            animator = GetComponent<Animator>();
            defaultSpeed = animator.speed;
            timer = Timer.CreateStopped();
            frozen = false;
            }
        
        public void DoFreezeFrame(Action callback = null)
        {
            if(!frozen)
            {
                animator.speed = 0;
            }
            timer = Timer.CreateWithCountdown(freezeTime);
            this.callback += callback;
            frozen = true;
            FreezeFrameUp.Invoke();
        }
        private void Update()
        {
            if(frozen && timer.CountdownOver)
            {
                frozen = false;
                animator.speed = defaultSpeed;
                FreezeFrameDown.Invoke();
                callback?.Invoke();
                callback = null;
            }
        }
    }
}