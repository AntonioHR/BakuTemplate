using UnityEngine.Rendering.Universal;

namespace PointNSheep.Tweens {
    public class FlashFadeLightIntensity : FlashFadeGenericBase<Light2D> {

        protected override void Refresh(Light2D r, float value) {
            r.intensity = value;
        }
    }
}
