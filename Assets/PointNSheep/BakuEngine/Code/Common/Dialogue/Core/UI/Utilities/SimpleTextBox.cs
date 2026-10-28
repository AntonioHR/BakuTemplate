using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using PointNSheep.Common.Utils;
using UnityEngine.Events;
using Febucci.UI;
using PointNSheep.BakuEngine.Utils;

namespace PointNSheep.Common.Dialogue
{
    public class SimpleTextBox : MonoBehaviour
    {
        UIFollowObject follow;
        public TextMeshProUGUI textMesh;
        public TypewriterByCharacter typewriter;

        public Image pin;
        [SerializeField] float scaleInTime = .5f;
        [SerializeField] bool ignoreTimeScale = false;
        public UnityEvent onShowDialogueBox, onStartedTyping, onFinishedTyping, onHideDialogueBox;

        private void Awake()
        {
            follow = GetComponent<UIFollowObject>();
            pin?.gameObject.SetActive(false);

            typewriter.onTextShowed.AddListener(OnTextShowed);
            
            if(pin != null && pin.isActiveAndEnabled && follow != null)
            {
                follow.offset += new Vector2(-pin.rectTransform.anchoredPosition.x, pin.rectTransform.rect.height);
            }
        }

        public void ShowTextForTime(string message, float duration, bool instant)
        {
            if(instant)
                ShowInstant(message);
            else
                ShowAnimated(message);
            
            Hide(duration);  
        }
        public void ShowTextIndefinetly(string message, bool instant)
        {
            if(instant)
                ShowInstant(message);
            else
                ShowAnimated(message);
        }
        public void Hide(float delay = 0, Action callback = null)
        {
            var seq = DOTween.Sequence();
            seq.AppendInterval(delay);
            seq.Append(transform.DOScale(0, scaleInTime));
            seq.OnComplete(() =>
            {
                onHideDialogueBox?.Invoke();
                Destroy(gameObject);
                callback?.Invoke();
            });
            seq.SetUpdate(ignoreTimeScale);
        }
        public void SnapTo(Transform target)
        {
            follow.target = target;
        }
        public void SetPinActive(bool active)
        {
            pin.gameObject.SetActive(active);
        }

        private void ShowAnimated(string message)
        {
            onShowDialogueBox?.Invoke();
            onStartedTyping?.Invoke();
            typewriter.TextAnimator.timeScale = ignoreTimeScale ? TimeScale.Unscaled : TimeScale.Scaled;
            typewriter.StartDisappearingText();
            typewriter.SkipTypewriter();
            typewriter.ShowText(message);
            
            var seq = DOTween.Sequence();
            //seq.AppendCallback(()=>textMesh.text = " ");
            seq.Append(transform.DOScale(0, scaleInTime).From());
            seq.AppendCallback(()=> typewriter.StartShowingText());
            //seq.Append(textMesh.DOText(message, charsPerSecond, " "));
            //seq.OnComplete(() => onFinishedTyping?.Invoke());
            //seq.SetUpdate(ignoreTimeScale);
        }
        private void ShowInstant(string message)
        {
            onShowDialogueBox?.Invoke();
            transform.DOScale(0, scaleInTime).From().SetUpdate(ignoreTimeScale);
            typewriter.ShowText(message);
            typewriter.StartShowingText();
            typewriter.SkipTypewriter();
            //textMesh.text = message;
        }



        private void OnTextShowed()
        {
            onFinishedTyping?.Invoke();
        }

    }
}