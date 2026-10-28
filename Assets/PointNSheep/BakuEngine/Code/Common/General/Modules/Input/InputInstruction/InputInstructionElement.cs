using TMPro;
using TriInspector;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.UI;
using Zenject;

namespace PointNSheep.BakuEngine.Input
{
    public class InputInstructionElement : MonoBehaviour
    {
        [SerializeField] private Image img;
        [SerializeField] private GameObject textContainer;
        [SerializeField] private TextMeshProUGUI textBox;
        [SerializeField] private TextMeshProUGUI resultTextBox;
        [SerializeField] private LocalizeStringEvent localizeEvent;

        [SerializeField] private  bool autoSetup = false;

      [ShowIf(nameof(autoSetup))]
        [SerializeField] private  InputActionReference autoSetupAction;
      [ShowIf(nameof(autoSetup))]
        [SerializeField] private  LocalizedString autoSetupResult;

        public UnityEvent RefreshedEvent;
        
        private RectTransform rectTransf;
        
        [Inject]
        private IControlSchemeSource _inputService;
        [Inject]
        private IInputDisplaySetProvider _displaySetProvider;
        public InputActionReference InputActionRef { get; private set; }

        private void Awake()
        {
            rectTransf = GetComponent<RectTransform>();
            _inputService.ControlSchemeChanged += OnControlSchemeChanged;
            localizeEvent.OnUpdateString.AddListener(OnStringUpdate);
        }

        private void Start()
        {
            if (autoSetup)
            {
                Show(autoSetupAction, autoSetupResult);
            }
        }
        private void OnDestroy()
        {
            if (_inputService != null)
            {
                _inputService.ControlSchemeChanged -= OnControlSchemeChanged;
            }
        }
        
        
        public void Show(InputActionReference inputActionRef, LocalizedString localizedString)
        {
            this.InputActionRef = inputActionRef;

            if (localizedString.IsEmpty)
            {
                resultTextBox.text = "";
                OnStringUpdate("");
            }
            else
            {
                localizeEvent.StringReference = localizedString;
                localizeEvent.RefreshString();
            }

            Refresh();
        }
        

        private void OnControlSchemeChanged(ControlSchemeId obj)
        {
            Refresh();
        }

        private void Refresh()
        {
            if(InputActionRef == null)
                return;
            
            InputActionsDisplaySetBase activeDisplaySet = _displaySetProvider.ActiveInputDisplaySet;
            
            activeDisplaySet.Setup(this);
            RefreshedEvent.Invoke();
            
            LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransf);
        }
        
        private void OnStringUpdate(string _)
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransf);

            // var layoutRectTransform = GetComponentInParent<LayoutGroup>().GetComponent<RectTransform>();
            //
            // LayoutRebuilder.ForceRebuildLayoutImmediate(layoutRectTransform);
            RefreshedEvent.Invoke();
        }

        public void SetupAction(Sprite icon)
        {
            textContainer.gameObject.SetActive(false);
            img.gameObject.SetActive(true);
            img.sprite = icon;
        }
        public void SetupAction(string value)
        {
            textContainer.gameObject.SetActive(true);
            img.gameObject.SetActive(false);
            textBox.text = value;
        }
    }

}