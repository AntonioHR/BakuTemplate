using System;
using PointNSheep.BakuEngine.UI;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using Object = UnityEngine.Object;

namespace PointNSheep.BakuEngine.Debugging
{
    public static class PnSDebugging
    {
        public const string DebugTag = "[PNS]";
        public static readonly Color WarningOrange = new Color(1, .45f, .15f);

        public static void Log(string message, Object obj = null, string category = null, Color? color = null)
        {
            string logMessage = FormatLogMessage(message, category);
            if (color.HasValue)
            {
                logMessage = logMessage.WithColor(color.Value);
            }

            Debug.Log(logMessage, obj);
        }

        public static void LogWarning(string message, Object obj = null, string category = null, Color? color = null)
        {
            string logMessage = FormatLogMessage(message, category);
            if (color.HasValue)
            {
                logMessage = logMessage.WithColor(color.Value);
            }

            Debug.LogWarning(logMessage, obj);
        }

        public static void LogError(string message, Object obj = null, string category = null, Color? color = null)
        {
            string logMessage = FormatLogMessage(message, category);
            if (color.HasValue)
            {
                logMessage = logMessage.WithColor(color.Value);
            }

            Debug.LogError(logMessage, obj);
        }

        // Assertions
        public static void Assert(bool value, string message, Object obj = null, string category = null)
        {
            Debug.Assert(value, FormatLogMessage(message, category), obj);
        }

        public static void AssertWarning(bool value, string message, Object obj = null, string category = null)
        {
            if (!value)
            {
                LogWarning(message, obj, category, WarningOrange);
            }
        }

        // Error popups
        public static void ShowErrorPopup(Exception e, Action callback = null, bool goToTitle = false)
        {
            ShowErrorPopup(e.Message + '\n' + e.StackTrace, callback, goToTitle);
        }

        public static void ShowErrorPopup(string msg, Action callback = null, bool goToTitle = false)
        {
            var p = PopupUtils.Spawn<GenericConfirmationPopupViewController, GenericConfirmationPopupView>();
            p.Show("Error", msg, (_) =>
            {
                callback?.Invoke();
                if (goToTitle)
                {
                    throw new NotImplementedException();
                    // MonoSceneManager.Instance.GoToTitle();
                }
            });
        }

        // ID Assertion
        public static void DoIDAssert(string guidObjObjID, MonoBehaviour script)
        {
            Debug.Assert(!string.IsNullOrEmpty(guidObjObjID),
                FormatLogMessage($"Incorrect Id in Object {script.gameObject.name} {script.GetType()}"),
                script.gameObject);
        }

        private static string FormatLogMessage(string message, string category = null)
        {
            string timestamp = $"[{DateTime.Now:HH:mm:ss.fff}]";
            string categoryTag = category != null ? $"[{category}]" : "";
            return $"{DebugTag} {timestamp} {categoryTag} {message}";
        }

        public static void InvokeWithErrorLog(this Action action)
        {   
            try
            {
                action?.Invoke();
            }
            catch (Exception e)
            {
                Debug.LogError(e);
                throw;
            }
        }
    }
}