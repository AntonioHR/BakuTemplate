using System;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.ChoiceSelection
{
    public interface IChoiceOption 
    {
        public string DisplayName { get; }
        public string Description { get; }
        public Sprite Icon { get; }
        public void Apply(CallbackContext context, Action callback);
    }
}