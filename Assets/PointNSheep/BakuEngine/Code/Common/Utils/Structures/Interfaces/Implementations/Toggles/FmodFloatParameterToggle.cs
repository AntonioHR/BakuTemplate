using System;
using FMOD.Studio;
using FMODUnity;

namespace PointNSheep.BakuEngine.Utils {
    [Serializable]
    public class FmodFloatParameterToggle : IToggle {
        public StudioEventEmitter emitter;
        public string id;
        public float upValue;
        public float downValue;
        public bool ignoreSeekerSpeed;
        public void SetOn(bool value) {
            emitter.SetParameter(id, value ? upValue : downValue, ignoreSeekerSpeed);
        }
    }
}
