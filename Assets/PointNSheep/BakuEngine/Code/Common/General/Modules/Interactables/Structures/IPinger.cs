using System;

namespace PointNSheep.BakuEngine.Interactables
{
    public interface IPinger
    {
        event Action<IPinger> pinged;
    }
}