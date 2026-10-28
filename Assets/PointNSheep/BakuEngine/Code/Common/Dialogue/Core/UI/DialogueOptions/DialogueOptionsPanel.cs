using PointNSheep.Common.Utils;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Yarn;
using Yarn.Unity;
using System.Linq;
using PointNSheep.BakuEngine.UI;
using PointNSheep.BakuEngine.UI.Focus;
using PointNSheep.BakuEngine.Utils;
using Zenject;

namespace PointNSheep.Common.Dialogue
{
    public class DialogueOptionsPanel : MonoBehaviour
    {
        //Serialized Fields
        [SerializeField] private float delayTime = .5f;
        [SerializeField] private Transform optionsParent;
        [SerializeField] private Button optionPrefab;
        [SerializeField] private FocusTarget focusTarget;
        //Private
        [Inject] private IDialogueCharacterProvider _dialogueCharacterProvider;
        private readonly List<Button> _buttons = new List<Button>();

        private void Awake()
        {
            focusTarget.enabled = false;
        }

        public async YarnTask<DialogueOption> RunOptions(DialogueOption[] dialogueOptions, bool autoClear = true)
        {
            var tcs = new YarnTaskCompletionSource<DialogueOption>();
            foreach (var option in dialogueOptions)
            {
                var o = option;

                if (option.IsAvailable)
                {
                    var instance = Instantiate(optionPrefab, optionsParent);
                    var txt = instance.GetComponentInChildren<TextMeshProUGUI>();
                    txt.text = option.Line.TextWithoutCharacterName.Text;
                    instance.onClick.AddListener(()=>tcs.TrySetResult(o));
                    _buttons.Add(instance);
                }
            }
            LayoutRebuilder.ForceRebuildLayoutImmediate(GetComponent<RectTransform>());
            
            await Awaitable.WaitForSecondsAsync(delayTime);
            focusTarget.enabled = true;
            var result = await tcs.Task;
            
            focusTarget.enabled = false;
            if (autoClear)
                Clear();
            return result;
        }

        public void Clear()
        {
            foreach (var button in _buttons)
            {
                Destroy(button.gameObject);
            }
            _buttons.Clear();
        }
    }
}