using System;
using UnityEngine;

namespace PointNSheep.BakuEngine.Combat.CombatStats {
    public interface IResource {
        event Action<bool> ReloadChanged;
        event Action<IResource> MaxChanged;
        event Action<IResource> CurrentChanged;
        float Max { get; }
        float Current { get; }
        int CurrentAsInt => Mathf.FloorToInt(Current);
        bool IsReloading { get;  }
        bool IsOnInfiniteMode { get; }
        float Fill { get; }
        float ReloadAlpha { get; }
    }

    public interface IResourceRef {
        IResource GetResource();
    }
}
