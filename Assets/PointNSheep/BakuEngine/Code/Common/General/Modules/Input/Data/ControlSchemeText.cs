using System;
using UnityEngine.Localization.SmartFormat.Core.Extensions;
using UnityEngine.Localization.SmartFormat.PersistentVariables;

namespace PointNSheep.BakuEngine.Input
{
    class ControlSchemeText : IVariable, IVariableValueChanged
    {
        public event Action<IVariable> ValueChanged;

        public string _value;
        public object Value
        {
            get => _value;
            set
            {
                if (value as string != _value)
                {
                    _value = value as string;
                    ValueChanged?.Invoke(this);
                }
            }
        }

        public object GetSourceValue(ISelectorInfo _) => Value;
    }
    
    
}
