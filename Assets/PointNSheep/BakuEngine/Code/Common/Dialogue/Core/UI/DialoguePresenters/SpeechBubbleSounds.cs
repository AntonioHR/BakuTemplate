using System;
using Febucci.UI.Core;
using FMODUnity;
using PointNSheep.BakuEngine.Debugging;
using PointNSheep.BakuEngine.Utils;
using PointNSheep.Common.Dialogue;
using UnityEngine;
using UnityEngine.Serialization;

namespace PointNSheep.BakuEngine.Dialogue.Core.UI.DialoguePresenters
{
    public class SpeechBubbleSounds : MonoBehaviour
    {
        [SerializeField] private EventReference defaultLetterEvent;
        [SerializeField] private EventReference dialogueOpenEvent, dialogueCloseEvent;
        [SerializeField] private UIFollowObject mouthFollower;


        public EventReference? LetterEventOverride { get; set; }


        private EventReference LetterEvent => LetterEventOverride ?? defaultLetterEvent;

        public float fastLetterThreshold = .1f;

        private Timer _letterIntervalTimer;
        private TypewriterCore _typewriter;
        private SpeechBubble _speechBubble;

        // private int _letterIndex;

        void Awake()
        {
            _letterIntervalTimer = Timer.CreateWithInfiniteElapsed();

            _speechBubble = transform.parent.GetComponentInChildren<SpeechBubble>();
            _typewriter = transform.parent.GetComponentInChildren<TypewriterCore>();

            _typewriter.onCharacterVisible.AddListener(OnTextCharacterVisible);
            _speechBubble.CharacterChanged += OnDialogueCharacterChanged;
            _speechBubble.StartedOpening += PlayDialogueOpenEvent;
            _speechBubble.Closed += PlayDialogueCloseEvent;
            OnDialogueCharacterChanged(_speechBubble.ActiveCharacter);
        }

        private void OnDestroy()
        {
            _speechBubble.CharacterChanged -= OnDialogueCharacterChanged;
            _speechBubble.StartedOpening -= PlayDialogueOpenEvent;
            _speechBubble.Closed -= PlayDialogueCloseEvent;
            _typewriter.onCharacterVisible.RemoveListener(OnTextCharacterVisible);
        }

        private void OnTextCharacterVisible(char arg0)
        {
            PlayDialogueLetterEvent();
        }

        private void OnDialogueCharacterChanged(DialogueCharacter dialogueCharacter)
        {
            var charName = dialogueCharacter == null ? "null" : dialogueCharacter.Id;
            // PnSDebugging.Log($"Character Changed, Character is now {charName} voice event override is now {dialogueCharacter?.voiceEvent.Path}", dialogueCharacter, category:"Audio", Color.violet);
            LetterEventOverride =  dialogueCharacter?.voiceEvent;
        }

        private void PlayDialogueOpenEvent()
        {
            PlayEvent(dialogueOpenEvent);
        }

        private  void PlayDialogueCloseEvent()
        {
            PlayEvent(dialogueCloseEvent);
        }
        private void PlayDialogueLetterEvent()
        {
            if (_letterIntervalTimer.ElapsedSeconds >= fastLetterThreshold)
            {
                PlayEvent(LetterEvent);
                _letterIntervalTimer.Restart();
            }
        }
        

        private void PlayEvent(EventReference e)
        {
            if (mouthFollower != null && mouthFollower.target != null)
                RuntimeManager.PlayOneShot(e, mouthFollower.target.position);
            else
                RuntimeManager.PlayOneShot(e);
        }
    }
}