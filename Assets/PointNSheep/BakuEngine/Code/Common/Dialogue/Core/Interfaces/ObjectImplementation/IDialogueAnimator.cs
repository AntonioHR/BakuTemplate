using System;
using UnityEngine;

namespace PointNSheep.Common.Dialogue
{
    public interface IDialogueAnimator
    {
        void ResetToIdle();
        void Play(string animation, bool looped, Action callback = null);
    }
}