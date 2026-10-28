using System;
using PointNSheep.BakuEngine.BakuVars;
using UnityEngine;
using PointNSheep.BakuEngine.BakuVars;

namespace PointNSheep.BakuEngine.Input
{
    [CreateAssetMenu(menuName = "Common/Input/Control Scheme Id Var")]
    public class ControlSchemeIdVar : BakuVar<ControlSchemeId>
    {
// #if !UNITY_EDITOR && (UNITY_SWITCH || UNITY_PS5 || UNITY_GAMECORE)
//         public override object DefaultValue => ControlSchemeId.Gamepad;
// #else
//         public override object DefaultValue => ControlSchemeId.Keyboard;
// #endif

        public ControlSchemeId Value
        {
            get => (ControlSchemeId)this.GetRawValue();
            set => this.SetRawValue(value);
        }

        public Type CheckType => typeof(Check);

        public StatusCheckBase GenerateCheck()
        {
            return new Check();
        }

        public class Check : StatusCheckBase<ControlSchemeId>
        {
            public enum Mode
            {
                Matches
            }

            public Mode mode;
            public ControlSchemeId id;

            protected override bool Perform(ControlSchemeId value)
            {
                Debug.Assert(mode == Mode.Matches);
                return id == value;
            }
        }
    }
}
