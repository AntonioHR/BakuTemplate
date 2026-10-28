using System;
using UnityEngine;

namespace PointNSheep.Common.Dialogue
{
    public interface IDialogueMover
    {
        bool IsMoving { get; }
        void MoveTo(Vector3 target, Action<bool> callback, float? speed, bool flip, string animation);
        void WarpTo(Vector3 position, bool applyZ);
        void LookAtDirection(Vector3 direcion);
    }
}