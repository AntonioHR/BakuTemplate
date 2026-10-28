using System;
using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.Common.Core;
using PointNSheep.BakuEngine.Core;
using PointNSheep.BakuEngine.Debugging;
using PointNSheep.BakuEngine.UI.MVC;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.UI
{
    [ProjectService]
    public class PopupSpawnService : BakuService<PopupConfigs>
    {
        private readonly IGlobalCanvasProvider _canvas;
        private readonly Dictionary<Type, PopupView> _popupPrefabs;
        private readonly DiContainer _defaultContainer;


        public PopupSpawnService(IGlobalCanvasProvider canvas, PopupConfigs configs, DiContainer container)
            :base(configs)
        {
            this._canvas = canvas;
            this._defaultContainer = container;
            
            _popupPrefabs = Resources.LoadAll<PopupView>(Configs.globalsPath).ToDictionary(p => p.GetType());
        }


        public TController SpawnPopupView<TController, TView>() where TView : PopupView
            where TController : IViewController<TView> => SpawnPopupView<TController, TView>(_defaultContainer);
        public TController SpawnPopupView<TController, TView>(DiContainer container) where TView : PopupView
            where TController : IViewController<TView>
        {
            try
            {
                var prefab = (TView)_popupPrefabs[typeof(TView)];
                var canvasLayer = _canvas.GetCanvas(prefab.canvasID);
                var p = container.InstantiatePrefabForComponent<TView>(prefab, canvasLayer.transform);
                var context = p.GetComponent<GameObjectContext>();

                var controller =  context.Container.Resolve<TController>();
                controller.OnSpawned();

                return controller;

            }
            catch (Exception e)
            {
                Debug.LogError($"Error while trying to instantiate popup of type {nameof(TView)}");
                Debug.LogException(e);
                throw;
            }
        }

        public TView SpawnSimplePopupView<TView>() where TView : PopupView => SpawnSimplePopupView<TView>(_defaultContainer);
        
        public TView SpawnSimplePopupView<TView>(DiContainer container) where TView : PopupView
        {
            var prefab = (TView)_popupPrefabs[typeof(TView)];

            var canvasLayer = _canvas.GetCanvas(prefab.canvasID);

            return container.InstantiatePrefabForComponent<TView>(prefab, canvasLayer.transform);
        }
    }
}