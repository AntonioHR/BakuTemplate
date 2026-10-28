using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using PointNSheep.BakuEngine.UI;
using PointNSheep.BakuEngine.UI.Focus;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Localization;
using UnityEngine.UI;

namespace PointNSheep.BakuEngine.Input
{
    public class InputInstructionPanel : MonoBehaviour
    {
        private const string DeleteInputActionName = "UI/Menu_Description_Next";
        private const string InfoInputActionName = "UI/Submit";
        [SerializeField] private Transform elementsParentOverride;
        [SerializeField] private InputInstructionElement elementPrefab;
        [SerializeField] private List<Entry> baseEntries = new();
        private bool wasSetup;
        private FocusTarget focusTarget;

        private Dictionary<string, bool> entryVisibility = new();
        private readonly Dictionary<string, InputInstructionElement> prompts = new();
        private RectTransform rectTransf;
        public RectTransform[] extraLayoutsToRefresh;

        private void Start()
        {
            if (!wasSetup)
            {
                RefreshEntries();
            }

            rectTransf = GetComponent<RectTransform>();
            focusTarget = GetComponentInParent<FocusTarget>();
            if (focusTarget != null)
            {
                focusTarget.Focused += OnFocused;
                focusTarget.Unfocused += OnUnfocused;
            }
        }

        public void RefreshEntries()
        {
            RefreshEntries(baseEntries);
        }

        private void RefreshEntries(IEnumerable<Entry> entries)
        {
            wasSetup = true;
            Clear();
            var parent = GetElementsParent();

            foreach (var entry in entries.Where(IsEntryVisible).ToArray())
            {
                var element = Instantiate(elementPrefab, parent);
                
                element.Show(entry.inputActionRef, entry.resultText);
                element.RefreshedEvent.AddListener(RefreshLayout);

                prompts.Add(entry.inputActionRef.name, element);
            }
            
            gameObject.RefreshLayoutGroupsImmediateAndRecursive();
            foreach (var extraLayout in extraLayoutsToRefresh)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(extraLayout);
            }
        }
        public void SetEntryVisible(string id, bool visible) {
            entryVisibility[id] = visible;
        }
        private bool IsEntryVisible(Entry e) {
            if (string.IsNullOrEmpty(e.id) || !entryVisibility.ContainsKey(e.id)) {
                return true;
            } else {
                return entryVisibility[e.id];
            }
        }

        private void RefreshLayout()
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransf);
        }

        private void Clear()
        {
            foreach (Transform child in GetElementsParent())
            {
                GameObject o;
                (o = child.gameObject).SetActive(false);
                Destroy(o);
            }

            prompts.Clear();
        }

        private void OnFocused(FocusChangeContextImpl ctx)
        {
            gameObject.SetActive(true);
        }

        private void OnUnfocused(FocusChangeContextImpl ctx)
        {
            gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            if (focusTarget != null)
            {
                focusTarget.Focused -= OnFocused;
                focusTarget.Unfocused -= OnUnfocused;
            }
        }

        [UsedImplicitly]
        public void DisplayDeletionPrompt()
        {
            if (prompts.TryGetValue(DeleteInputActionName, out var elementToActivate))
                elementToActivate.gameObject.SetActive(true);
        }

        [UsedImplicitly]
        public void DoNotDisplayDeletionPrompt()
        {
            if (prompts.TryGetValue(DeleteInputActionName, out var elementToDeactivate))
                elementToDeactivate.gameObject.SetActive(false);
        }

        [UsedImplicitly]
        public void DisplayInfoPrompt()
        {
            if (prompts.TryGetValue(InfoInputActionName, out var elementToActivate))
                elementToActivate.gameObject.SetActive(true);
        }

        [UsedImplicitly]
        public void DoNotDisplayInfoPrompt()
        {
            if (prompts.TryGetValue(InfoInputActionName, out var elementToDeactivate))
                elementToDeactivate.gameObject.SetActive(false);
        }

        private Transform GetElementsParent() => elementsParentOverride == null ? transform : elementsParentOverride;


        [Serializable]
        public class Entry {
            public string id;
            public InputActionReference inputActionRef;
            public LocalizedString resultText;
        }
    }
}