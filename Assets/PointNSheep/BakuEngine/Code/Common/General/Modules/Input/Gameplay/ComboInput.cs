using System;
using System.Linq;
using PointNSheep.BakuEngine.IdSets;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.Input
{    
    public enum InputMode
    {
        Press, WaitAndPress, Release, Hold
    }
    [Serializable]
    public class ComboInputDescription
    {
        [FromIdSet(ComboInputSet.ProviderId)]
        public string command;
        public InputMode mode;
        public bool ignoreBufferedInput = false;
        [FromIdSet(ComboInputSet.ProviderId)]
        public string[] modifiers;
    }
    [Serializable]
    public class ComboInput
    {
        [FromIdSet]
        public string command;
        public InputMode mode;
        public Vector2 direction;
        private string[] modifiers;
        public Timer inputTime;
        public bool WasBuffered => inputTime.ElapsedSeconds > 0 && mode != InputMode.Hold;

        private ComboInput()
        {
            inputTime = Timer.CreateAndStart();
        }
        public ComboInput(string command, InputMode mode, Vector2 direction) : 
            this(command, mode, direction, Array.Empty<string>())
        {

        }
        public ComboInput(string command, InputMode mode, Vector2 direction, string[] modifiers):this()
        {
            this.command = command;
            this.mode = mode;
            this.direction = direction;
            this.modifiers = modifiers;
        }

        public bool HasModifier(string m)
        {
            return modifiers.Contains(m);
        }
    }

    public static class ComboInputHelpers
    {
        public static bool ButtonPressedOrHeld(this InputMode mode)
        {
            return mode == InputMode.Press || mode == InputMode.WaitAndPress || mode == InputMode.Hold;
        }
        public static bool ButtonPressed(this InputMode mode)
        {
            return mode == InputMode.Press || mode == InputMode.WaitAndPress;
        }
        public static bool IsPartialMatch(this InputMode mode, InputMode other)
        {
            return mode == InputMode.Press && other == InputMode.WaitAndPress;
        }
        public static bool Matches(this ComboInputDescription description, ComboInput input)
        {
            return description.command == input.command
                && (input.mode == description.mode || description.mode.IsPartialMatch(input.mode))
                && (description.modifiers.All(input.HasModifier))
                && (!description.ignoreBufferedInput || !input.WasBuffered);
        }
    }
}