using System;
using PointNSheep.Common.Utils;
using DG.Tweening;
using PointNSheep.BakuEngine.Utils;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PointNSheep.Common.Dialogue
{
    [RequireComponent(typeof(RectTransform))]
    [RequireComponent(typeof(HorizontalLayoutGroup))]
    public class TextBoxFlipper: MonoBehaviour
    {
        public Image pin;

        public Image[] extraPins;


        private RectTransform rectTransform;
        private HorizontalLayoutGroup outerGroup;
        private Vector2 leftPinPos;
        private Vector2[] leftPinPositions;
        private bool centerBox = false;
        public float pivotX => centerBox ? .5f : 0;
        private bool isLeftSide = true;

        private void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
            outerGroup = GetComponent<HorizontalLayoutGroup>();
            var follow = GetComponent<UIFollowObject>();

            if (follow != null && follow.enabled)
            {
                follow.SetToCanvasLeftSide += OnLeftSide;
                follow.SetToCanvasRightSide += OnRightSide;
                follow.ForcedUnderChanged += OnForcedUnder;

                if (pin != null)
                    leftPinPos = pin.rectTransform.anchoredPosition;

                leftPinPositions = new Vector2[extraPins.Length];

                for (int i = 0; i < extraPins.Length; i++)
                {
                    leftPinPositions[i] = extraPins[i].rectTransform.anchoredPosition;
                }
            }
        }

        private void OnForcedUnder(bool forced)
        {
            pin.enabled = !forced;
        }

        private void OnRightSide()
        {
            isLeftSide = false;
            outerGroup.childAlignment = centerBox ? TextAnchor.UpperCenter : TextAnchor.UpperRight;
            rectTransform.pivot = new Vector2(1 - pivotX, 0);
            if(pin != null)
            {
                UpdatePinRightSide(this.pin, leftPinPos);
            }
            for (int i = 0; i < extraPins.Length; i++)
            {
                UpdatePinRightSide(extraPins[i], leftPinPositions[i]);
            }
        }
        private void OnLeftSide()
        {
            isLeftSide = true;
            outerGroup.childAlignment = centerBox ? TextAnchor.UpperCenter : TextAnchor.UpperLeft;
            rectTransform.pivot = new Vector2(pivotX, 0);
            
            if(pin != null)
            {
                UpdatePinLeftSide(pin, leftPinPos);
            }

            for (int i = 0; i < extraPins.Length; i++)
            {
                UpdatePinLeftSide(extraPins[i], leftPinPositions[i]);
            }
        }

        private static void UpdatePinRightSide(Image pin, Vector2 left)
        {
            pin.rectTransform.anchorMax = pin.rectTransform.anchorMax.WithX(1);
            pin.rectTransform.anchorMin = pin.rectTransform.anchorMax.WithX(1);
            pin.rectTransform.localScale = pin.rectTransform.localScale.WithX(-1);
            pin.rectTransform.anchoredPosition = new Vector2(-left.x, left.y) + Vector2.left * pin.rectTransform.sizeDelta.x;
        }


        private static void UpdatePinLeftSide(Image pin, Vector2 leftPinPos)
        {
            pin.rectTransform.anchorMax = pin.rectTransform.anchorMax.WithX(0);
            pin.rectTransform.anchorMin = pin.rectTransform.anchorMax.WithX(0);
            pin.rectTransform.localScale = pin.rectTransform.localScale.WithX(1);
            pin.rectTransform.anchoredPosition = leftPinPos;
        }

        public void UpdateCentered(bool value)
        {
            this.centerBox = value;
            if(isLeftSide)
                OnLeftSide();
            else
                OnRightSide();
        }
    }
}