using PointNSheep.BakuEngine.Core;
using PointNSheep.BakuEngine.UI;
using PointNSheep.BakuEngine.Utils;
using TMPro;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.FloatingMessage {
    
    [ProjectService]
    public class FloatingMessageManager : BakuService<FloatingMessageConfigs>, IInitializable {
        private GlobalCanvasService _canvasService;
        private readonly IInstantiator _instantiator;
        private readonly FloatingMessageConfigs _configs;    
        private GameObject messageContainer;
        private Camera mainCam;
        private readonly Canvas _canvas;

        public FloatingMessageManager(GlobalCanvasService canvasService, FloatingMessageConfigs configs, IInstantiator instantiator):base(configs)
        {
            this._canvasService = canvasService;
            this._configs = configs;
            _instantiator = instantiator;
            mainCam = Camera.main;
            _canvas = canvasService.GetCanvas(this._configs.canvasId);
        }

        public void Initialize()
        {
            messageContainer = Object.Instantiate(_configs.messageContainerPrefab, _canvas.transform);
        }
        
        public void SpawnGlobalMessage(string message) {
            TextMeshProUGUI txt = _instantiator.InstantiatePrefabForComponent<TextMeshProUGUI>(_configs.globalMessagePrefab, messageContainer.transform);
            txt.text = message;
            txt.DOFloatingMessage(0, _configs.appearTime, _configs.stayTime, _configs.hideTime);
        }
        public void SpawnMessage(string message, Vector3 worldPos) {
            TextMeshProUGUI txt = _instantiator.InstantiatePrefabForComponent<TextMeshProUGUI>(_configs.messagePrefab, messageContainer.transform);
            txt.transform.position = mainCam.WorldToScreenPoint(worldPos);
            txt.text = message;
            txt.DOFloatingMessage(_configs.upMovement, _configs.appearTime, _configs.stayTime, _configs.hideTime);
        }
        
        public void SpawnMessage(string message, Transform target, float offset = .5f) {
            TextMeshProUGUI txt = _instantiator.InstantiatePrefabForComponent<TextMeshProUGUI>(_configs.messagePrefab, messageContainer.transform);
            var follow = txt.GetOrAddComponent<UIFollowObject>();
            follow.target = target;
            txt.text = message;
            txt.DOFloatingMessageFollow(follow, _configs.upMovement, _configs.appearTime, _configs.stayTime, _configs.hideTime, upBaseOffset:offset);
        }
    }

}
