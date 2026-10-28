using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace PointNSheep.BakuEngine.Utils
{
    public static class TweenExtensions
    {
        //Public Functions
        public static Sequence DOFloatingMessage(this TextMeshProUGUI txt, float upMovement, float appearTime, float stayTime, float hideTime, bool autoDestroy = true) {
            var seq = DOTween.Sequence();
            if(!Mathf.Approximately(upMovement, 0))
                seq.Append(txt.transform.DOMoveY(upMovement, appearTime).SetRelative());
            seq.Join(txt.DOFade(0, appearTime).From());
            seq.AppendInterval(stayTime);
            seq.Append(txt.DOFade(0, hideTime));
            if (autoDestroy) {
                seq.AppendCallback(() => {
                    Object.Destroy(txt.gameObject);
                });
            }
            return seq;
        }
        
        public static Sequence DOFloatingMessageFollow(this TextMeshProUGUI txt, UIFollowObject follow, float upMovement, float appearTime, float stayTime, float hideTime, bool autoDestroy = true, float upBaseOffset = 0) {
            var seq = DOTween.Sequence();
            follow.offset += Vector2.up * upBaseOffset;
            follow.Refresh();
            seq.Append(DOTween.To((f)=>follow.offset = Vector2.up * f, follow.offset.y, upMovement, appearTime).SetRelative());
            seq.Join(txt.DOFade(0, appearTime).From());
            seq.AppendInterval(stayTime);
            seq.Append(txt.DOFade(0, hideTime));
            if (autoDestroy) {
                seq.AppendCallback(() => {
                    Object.Destroy(txt.gameObject);
                });
            }
            return seq;
        }
        public static Tween DOText(this TextMeshProUGUI textMesh, string message, float charsPerSecond, string blank = "")
        {
            var show = DOTween.Sequence();
            show.AppendCallback(()=>textMesh.text = blank);
            show.Append(DOTween.To(() => textMesh.text, (value) => textMesh.text = value, message, message.Length / charsPerSecond).SetEase(Ease.Linear).SetUpdate(UpdateType.Fixed));
            return show;

        }
        public static Tween DONumberTextBySpeed(this TextMeshProUGUI textMesh, int finalValue, float speed)
        {
            var show = DOTween.Sequence();
            int start = 0;
            show.AppendCallback(() => start = int.Parse(textMesh.text));
            show.Append(DOTween.To(() => start, (value) => textMesh.text = value.ToString(), finalValue, Mathf.Abs(finalValue-start)/speed).SetEase(Ease.Linear).SetUpdate(UpdateType.Fixed));
            return show;

        }
        public static Tween DONumberText(this TextMeshProUGUI textMesh, int finalValue, float time)
        {
            var show = DOTween.Sequence();
            int start = 0;
            show.AppendCallback(() => start = int.Parse(textMesh.text));
            show.Append(DOTween.To(() => start, (value) => textMesh.text = value.ToString(), finalValue, time).SetEase(Ease.Linear).SetUpdate(UpdateType.Fixed));
            return show;

        }
        public static Tween DoIntensity(this Light2D target, float endValue, float duration)
        {
            TweenerCore<float, float, FloatOptions> t = DOTween.To(() => target.intensity, x => target.intensity = x, endValue, duration);
            t.SetTarget(target);
            return t;
        }
        public static Tween DoColor(this Light2D target, Color endValue, float duration)
        {
            TweenerCore<Color, Color, ColorOptions> t = DOTween.To(() => target.color, x => target.color = x, endValue, duration);
            t.SetTarget(target);
            return t;
        }
        
        #region Private Functions
        #endregion
    }
}