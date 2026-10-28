using System;
using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.Common;
using PointNSheep.BakuEngine.Core;
using PointNSheep.BakuEngine.GameStructure.Registries;
using UnityEngine;
using Zenject;
using Object = UnityEngine.Object;

namespace PointNSheep.BakuEngine.UI
{
    
    [ProjectService]
    public class GlobalCanvasService : BakuService, IGlobalCanvasProvider, IDisposable
    {
        public Canvas DefaultCanvas { get; private set; }

        private readonly GlobalCanvasConfigs _configs;
        private Dictionary<string, Canvas> _canvasTable;
        private Dictionary<string, GlobalCanvasConfigs.CanvasConfigs> _configsTable;
        private readonly GroupRoot _groupRoot;
        private readonly ISingleRegistry<Camera> _camera;
        

        private GlobalCanvasService(GlobalCanvasConfigs configs, GroupRoot groupRoot, ISingleRegistry<Camera> camera)
        {
            this._configs = configs;
            this._groupRoot = groupRoot;
            _camera = camera;
        }
        
        [Inject]
        public void Initialize()
        {
            _canvasTable = new Dictionary<string, Canvas>();
            _configsTable = _configs.canvasConfigs.ToDictionary(c=>c.id);
            _camera.CurrentChanged += OnCameraChanged;

            DefaultCanvas = GenerateCanvas(_configs.defaultCanvasConfigs);
            if(!string.IsNullOrEmpty(_configs.defaultCanvasConfigs.id))
            {
                _canvasTable.Add(_configs.defaultCanvasConfigs.id, DefaultCanvas);
            }
        }
        public void Dispose()
        {
            _camera.CurrentChanged -= OnCameraChanged;
        }

        private void OnCameraChanged(Camera mainCamera)
        {
            foreach (var canvas in _canvasTable.Values)
            {
                //Check for when game is shutting down
                if(canvas == null)
                    continue;
                
                canvas.worldCamera = mainCamera;
            }
        }


        public Canvas GetCanvas(string id)
        {
            MakeSureCanvasExists(id);
            return _canvasTable[id];
        }


        private Canvas GenerateCanvas(GlobalCanvasConfigs.CanvasConfigs canvasConfigs = null)
        {
            //No need for Dependency Injection here
            var prefab = canvasConfigs?.canvasOverride != null ? canvasConfigs.canvasOverride : _configs.canvasPrefab; 
            var result = Object.Instantiate(prefab, _groupRoot.transform);

            if(canvasConfigs != null)
            {
                result.sortingOrder = canvasConfigs.order;
            }
            return result;
        }
        private void MakeSureCanvasExists(string id)
        {
            if (!_canvasTable.ContainsKey(id))
                _canvasTable.Add(id, GenerateCanvas(GetConfigFor(id)));
        }

        private GlobalCanvasConfigs.CanvasConfigs GetConfigFor(string id)
        {
            return _configsTable.ContainsKey(id) ? _configsTable[id] : null;
        }

    }
}