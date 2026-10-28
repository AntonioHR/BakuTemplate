using System;
using System.Threading;
using DG.Tweening;
using PointNSheep.BakuEngine.Debugging;
using PointNSheep.BakuEngine.Utils;
using PointNSheep.Common.Dialogue;
using UnityEngine;
using Yarn.Unity;

namespace PointNSheep.BakuEngine.Dialogue.Core.UI.DialoguePresenters
{
	public class SpeechBubble : MonoBehaviour, IDialogueBox
	{
		#region State Enum
		public enum State
		{
			Opening,
			Open,
			Closing,
			Closed,
			Resizing
		}
		#endregion
		#region Events
		public event Action StartedClosing;
		public event Action Closed;
		public event Action StartedOpening;
		public event Action Opened;
		public event Action ResizeStarted;
		public event Action<DialogueCharacter> CharacterChanged;
		#endregion
		#region Private Variables
		private Observable<DialogueCharacter> _activeCharacter;
		private Tween _closeTween;

		private SpeechBubbleOperation _activeOperation;
		// private SpeechBubbleOpen _openAnimation;
		private State _state;
		#endregion
		#region Serialized Fields

		[SerializeField] private UIFollowObject follow;
		[SerializeField] private CharacterLabel label;
		[SerializeField] private RectTransform pin;
		[SerializeField] private SpeechBubbleFrame frame;
		[SerializeField] private SpeechBubbleAnimationParams animationParams;

		#endregion
		#region public Properties
		public DialogueCharacter ActiveCharacter => _activeCharacter.Value;
		public bool IsOpen => _state == State.Open;
		public bool IsClosed => _state == State.Closed;
		public bool IsClosing => _state == State.Closing;

		#endregion

		private void Awake()
		{
			CloseInstantly();
			_activeCharacter.AddListener(FireCharacterChanged);
			var offsetsInit = new SpeechBubbleOffsetsInit(pin, follow);
			offsetsInit.Init();
		}

		private void OnDestroy()
		{
			_activeCharacter.Dispose();
		}

		#region Public Methods
		public async YarnTask SwitchToCharacter(DialogueCharacter target,
			CancellationToken cancellationToken, Action prepareTextCallback = null)
		{
			if (_activeCharacter.Value == target)
			{
				PnSDebugging.Log($"Ignoring Character switch because character is already{_activeCharacter.Value?.Id ?? "null"}", gameObject, category:nameof(SpeechBubble), color:Color.hotPink);
				await Awaitable.EndOfFrameAsync(cancellationToken);
				return;
			}
			
			
			await Close(cancellationToken);
			if(cancellationToken.IsCancellationRequested) return;
			PnSDebugging.Log($"Dialogue Box switching character from{_activeCharacter.Value?.name} to {target?.name ?? "null"}", gameObject, category:nameof(SpeechBubble), color:Color.hotPink);
			_activeCharacter.Value = target;
			prepareTextCallback?.Invoke();
			label.SetCharacter(target);
			if(target != null && !target.nameHidden)
				label.Show();
			PrepareForCharacter(target);
			await Open(cancellationToken);
		}
		public async YarnTask ResizeToMatchText(Action textResizeCallback, CancellationToken cancellationToken)
		{
			var op = new SpeechBubbleResize(frame, animationParams, textResizeCallback, cancellationToken);
			ResizeStarted?.Invoke();
			await RunOperation(op);
		}
		public void CloseInstantly()
		{
			if(_state == State.Closed)
				return;

			if (_activeOperation != null)
			{
				_activeOperation.Cancel();
			}
				
			PnSDebugging.Log($"Dialogue Box Closing - Instant", category:nameof(SpeechBubble), color:Color.hotPink);
			BeforeClose();
			transform.localScale = Vector2.zero;
			_state = State.Closed;
			OnClosed();
		}
		
		#endregion

		#region Async Operations
		private async YarnTask Open(CancellationToken cancellationToken)
		{
			await AwaitUntilCanOpen();
			if(_state == State.Open) return;
			Debug.Assert(_state == State.Closed);
			
			StartedOpening?.Invoke();
			await RunOperation(new SpeechBubbleOpen(frame, animationParams, cancellationToken));
			
			if(cancellationToken.IsCancellationRequested) return;
			
			Opened?.Invoke();
			await YarnTask.Yield();
			

		}
		public async YarnTask Close(CancellationToken cancellationToken)
		{
			PnSDebugging.Log($"Close Triggered from state: {_state}", category:nameof(SpeechBubble), color:Color.hotPink);
			await AwaitUntilCanClose();
			if (_state == State.Closed)
			{
				PnSDebugging.Log($"Dialogue Box Already Closed, Completing Operation", category:nameof(SpeechBubble), color:Color.hotPink);;
				return;
				
			}
			
			Debug.Assert(_state == State.Open);
			BeforeClose();
			PnSDebugging.Log($"Dialogue Box Closing, scale: {transform.localScale}", category:nameof(SpeechBubble), color:Color.hotPink);
			await RunOperation(new SpeechBubbleClose(frame, animationParams, cancellationToken));
			if(cancellationToken.IsCancellationRequested || this == null) return;
			
			OnClosed();
		}

		private async YarnTask AwaitUntilCanClose()
		{
			switch (_state)
			{
				case State.Open:
					//Can Close. Do Nothing
					break;
				case State.Closed:
					//Already Closed. Do Nothing
					break;
				case State.Closing:
					Debug.Assert(_activeOperation is SpeechBubbleClose);
					await AwaitOperations();
					break;
				case State.Opening:
					Debug.Assert(_activeOperation is SpeechBubbleOpen);
					await AwaitOperations();
					break;
				case State.Resizing:
					Debug.Assert(_activeOperation is SpeechBubbleResize);
					await AwaitOperations();
					break;
				default:
					throw new ArgumentOutOfRangeException();
			}
		}

		private async YarnTask AwaitUntilCanOpen()
		{
			switch (_state)
			{
				case State.Open:
					//Already Open. Do Nothing
					return;
				case State.Closed:
					//Can Open. Do Nothing
					break;
				case State.Closing:
					Debug.Assert(_activeOperation is SpeechBubbleClose);
					await AwaitOperations();
					break;
				case State.Opening:
					Debug.Assert(_activeOperation is SpeechBubbleOpen);
					await AwaitOperations();
					return;
				case State.Resizing:
					Debug.Assert(_activeOperation is SpeechBubbleResize);
					await AwaitOperations();
					return;
				default:
					throw new ArgumentOutOfRangeException();
			}
		}

		private async YarnTask RunOperation(SpeechBubbleOperation op)
		{
			_state = op.RunningState;
			_activeOperation = op;
			try
			{
				await _activeOperation.Run();
			}
			catch (Exception e)
			{
				PnSDebugging.Log($"Error running operation {op.GetType().Name}: {e}", category:nameof(SpeechBubble), color:Color.hotPink);
				Clear();
				throw;
			}
			Clear();

			void Clear()
			{
				if (_activeOperation == op)
				{
					_state = op.CompleteState;
					_activeOperation = null;
				}
			}
		}
		#endregion


		private void BeforeClose()
		{
			StartedClosing?.Invoke();
			_activeCharacter.Value = null;
			label.Hide();
		}

		private void OnClosed()
		{
			PnSDebugging.Log($"Dialogue Box Closed, scale: {transform.localScale}", category:nameof(SpeechBubble), color:Color.hotPink);
			_state = State.Closed;
			Closed?.Invoke();
		}
		private void PrepareForCharacter(DialogueCharacter target)
		{
			follow.target = target.Mouth;
		}
		private void FireCharacterChanged(DialogueCharacter obj)
		{
			CharacterChanged?.Invoke(obj);
		}


		public async YarnTask AwaitOperations()
		{
			bool Check() => _activeOperation == null;

			await YarnTask.WaitUntil(Check);
		}

		async YarnTask IDialogueBox.Hide()
		{
			PnSDebugging.Log($"Triggered Hide via IDialogueBox. Hide() called. Closing Dialogue Box. State is {_state}", category:nameof(SpeechBubble), color:Color.hotPink);;
			await Close(CancellationToken.None);
			await YarnTask.Yield();
		}

		void IDialogueBox.HideInstant()
		{
			CloseInstantly();
		}
	}
}