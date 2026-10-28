using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DG.Tweening;
using Febucci.UI.Core;
using PointNSheep.BakuEngine.Debugging;
using UnityEngine;
using Yarn.Unity;

namespace PointNSheep.Common.Dialogue
{
	public static class YarnUtils
	{
		public static async YarnTask ShowTextAsync(this TypewriterCore typeWriter, CancellationToken hurryUpToken, CancellationToken lineCancelToken)
		{
			typeWriter.StartShowingText(restart:true);
			await typeWriter.AwaitShowText(hurryUpToken, lineCancelToken);
		}
		public static async YarnTask AwaitShowText(this TypewriterCore typeWriter, CancellationToken hurryUpToken,
			CancellationToken cancellationToken)
		{
			bool shown;

			void OnShown()
			{
				shown = true;
			}
			
			if (cancellationToken.IsCancellationRequested || hurryUpToken.IsCancellationRequested)
			{
				PnSDebugging.Log("Cancellation Requested", category:"Dialogue Box");
				return;
			}
			
			
			await YarnTask.Yield();
			shown = !typeWriter.isShowingText;
			typeWriter.onTextShowed.AddListener(OnShown);

			while (!cancellationToken.IsCancellationRequested && !hurryUpToken.IsCancellationRequested && !shown)
			{
				await YarnTask.Yield();
			}

			if (typeWriter != null && typeWriter.isShowingText && !shown)
			{
					typeWriter.SkipTypewriter();
			}
			
			typeWriter.onTextShowed.RemoveListener(OnShown);
		}
		
		public static async YarnTask DisappearTextAsync(this TypewriterCore typeWriter, CancellationToken token)
		{
			if (typeWriter == null || !typeWriter.isActiveAndEnabled)
			{
				PnSDebugging.Log("Typewriter is Null", category: "Dialogue Box");
				return;
			}

			typeWriter.StartDisappearingText();
			await typeWriter.AwaitDisappearText(token);
		}
		public static async YarnTask AwaitDisappearText(this TypewriterCore typeWriter, CancellationToken token)
		{
			if (token.IsCancellationRequested)
			{
				if(typeWriter != null)
					typeWriter.SkipTypewriter();
				return;
			}
			await YarnTask.Yield();

			while (!token.IsCancellationRequested && typeWriter.isHidingText)
			{
				await YarnTask.Yield();
			}
			if(token.IsCancellationRequested && typeWriter != null)
				typeWriter.SkipTypewriter();
		}

		public static async YarnTask AwaitWithCancellationToken(this Tween tween, CancellationToken token, bool alwaysComplete = true)
		{
			try
			{
				await YarnTask.WaitUntil(CheckTween, token);
			}
			catch (OperationCanceledException e)
			{
				if (tween != null && tween.IsActive())
				{
					// PnSDebugging.Log($"Tween cancelled, killing/completing {tween}", category:"Tweens");
					if(alwaysComplete)
						tween.Complete();
					else
						tween.Kill();
				}
				Debug.Log(e);
				throw;
			}

			bool CheckTween()
			{
				return tween == null || !tween.active || tween.IsComplete();
			}
		}

		public static string GetLineText(this LocalizedLine dialogueLine)
		{
			return dialogueLine.HasCharacterName() ? dialogueLine.TextWithoutCharacterName.Text : dialogueLine.Text.Text;
		}

		public static bool HasCharacterName(this LocalizedLine dialogueLine)
		{
			string lineChar = dialogueLine.CharacterName;
			bool hasCharacterName = !string.IsNullOrEmpty(lineChar) && IsValidName(lineChar);
			return hasCharacterName;
		}
		public static bool IsValidName(string lineChar)
		{
			return !lineChar.Contains(' ') && !lineChar.Contains('<');
		}

		public static bool OptionsInvalid(DialogueOption[] dialogueOptions)
		{
			return !dialogueOptions.Any(o => o.IsAvailable);
		}

		public static void ClearOnceVars(this VariableStorageBehaviour storage)
		{
			const string oncePrefix = "$Yarn.Internal.Once";
			var onceVars = storage.GetAllVariables()
				.BoolVariables.Keys
				.Where(k => k.Substring(0, oncePrefix.Length) == oncePrefix);
			
			foreach (var once in onceVars)
			{
				storage.SetValue(once, false);
			}
		}

		public static void ClearViewCountVars(this VariableStorageBehaviour storage)
		{
			const string viewCountPrefix = "$Yarn.Internal.Content.ViewCount";
			var onceVars = storage.GetAllVariables()
				.FloatVariables.Keys
				.Where(k => k.Substring(0, viewCountPrefix.Length) == viewCountPrefix);
			
			foreach (var viewCount in onceVars)
			{
				storage.SetValue(viewCount, 0);
			}
		}

		public static void PrintAllVars(this VariableStorageBehaviour storage)
		{
			var allVars = storage.GetAllVariables();
			
			PnSDebugging.Log($"Printing Bool Vars Yarn");
			foreach (var var in allVars.BoolVariables)
			{
				PnSDebugging.Log($"Var - {var.Key} : {var.Value}", category:"Yarn");
			}
			PnSDebugging.Log($"Printing Float Vars Yarn");
			foreach (var var in allVars.FloatVariables)
			{
				PnSDebugging.Log($"Var - {var.Key} : {var.Value}", category:"Yarn");
			}
			PnSDebugging.Log($"Printing String Vars Yarn");
			foreach (var var in allVars.StringVariables)
			{
				PnSDebugging.Log($"Var - {var.Key} : {var.Value}", category:"Yarn");
			}
			
		}
		public static async void FireAndForget(this Func<YarnTask> task, string context = null)
		{
			try 
			{
				Debug.Log($"Awaiting {context ?? task.Method.Name}...");
				await task.Invoke();
			}
			catch (Exception ex)
			{
				Debug.LogError($"Async operation failed{(context != null ? $" in {context}" : "")}: {ex}");
			}
		}
	}
}