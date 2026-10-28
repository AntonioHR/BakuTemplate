using System;
using System.Collections;
using PointNSheep.BakuEngine.UI.MVC;
using TriInspector;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.UI
{
    public class PopupCloseParameters
    {
        public bool triggerEffects;

        public static PopupCloseParameters Default => new PopupCloseParameters()
        {
            triggerEffects = true
        };

        public static PopupCloseParameters NoEffects => new PopupCloseParameters()
        {
            triggerEffects = false
        };
    }
    [RequireComponent(typeof(GameObjectContext))]
    public abstract class PopupView : MonoBehaviour, IView
    {
        [Dropdown(nameof(canvasNames))]
        public string canvasID;

        private bool _closed;

        public event Action<PopupCloseParameters> Closed;
        public event Action Destroyed;

        public void Close()
        {
            Close(PopupCloseParameters.Default);
        }
        public void CloseNoEffects()
        {
            Close(PopupCloseParameters.NoEffects);
        }
        protected void Close(PopupCloseParameters parameters)
        {
            if(_closed)
                return;
            _closed = true;
            Destroy(gameObject);
            Closed?.Invoke(parameters);
        }

        protected virtual void Start()
        {
        }
        private void OnDestroy()
        {
            Cleanup();
            Destroyed?.Invoke();
        }

        protected virtual void Cleanup() { }
        private static string[] canvasNames => GlobalCanvasIdsEditorHelper._GetCanvasIdsStatic();
    }
}