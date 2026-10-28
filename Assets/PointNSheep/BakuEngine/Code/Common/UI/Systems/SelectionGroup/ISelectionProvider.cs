using System;

namespace PointNSheep.BakuEngine.UI.SelectionGroup
{
    public interface ISelectionProvider
    {
        ISelectionElement Selection { get; }

        event Action<ISelectionElement> SelectionChanged;
    }
}