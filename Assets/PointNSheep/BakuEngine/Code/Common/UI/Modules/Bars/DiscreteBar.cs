using System;
using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using UnityEngine;
using UnityEngine.UI;

namespace PointNSheep.BakuEngine.UI.Bars
{
    public class DiscreteBar : MonoBehaviour {
        public enum EmptySpriteBehaviour { None, Deactivate, Disable }
        public event Action Rebuild;
        public event Action<int, int> RefreshedValue;
        [SerializeReference] public IBehaviour<DiscreteBar>[] behaviours;
        public Transform container;
        public Image elementPrefab;
        public bool toggleSprites = true;
        [ShowIf(nameof(toggleSprites))]
        public EmptySpriteBehaviour emptySpriteBehaviour = EmptySpriteBehaviour.Deactivate;
        [ShowIf(nameof(toggleSprites))]
        public Sprite filledSprite;
        [ShowIf(nameof(toggleSprites))]
        public Sprite emptySprite;
        public bool clearOnInit = true;
        public GameObject[] clearExceptions;
        public GameObject emptyBarToggle;

        private Observable<int> ShownValue;

        public int Max => elements.Count;

        private List<Image> elements = new List<Image>();
        public IReadOnlyList<Image> SpawnedElements => elements.AsReadOnly(); 
        private void Awake() {
            ShownValue = new Observable<int>(-1, OnShownValueRefresh);
            behaviours.InitBehaviours(this);
            if(container == null)
                container = transform;
        }
        private void Start() {
        }

        public void Build(int startingValue, int max)
        {
            if(clearOnInit)
                Clear();
            
            for (int i = 0; i < max; i++)
            {
                elements.Add(Instantiate(elementPrefab, container));
            }
            Rebuild?.Invoke();

            SetValue(startingValue);
        }

        private void Clear()
        {
            foreach (Transform child in container)
            {
                if(Array.IndexOf(clearExceptions, child.gameObject) == -1 && child.gameObject != emptyBarToggle)
                    Destroy(child.gameObject);
            }
            
            elements.Clear();
        }

        public void SetValue(int value) {
            ShownValue.Value = value;
        }
        private void OnShownValueRefresh(int previousValue, int value) {
            if (toggleSprites) {
                for (int i = 0; i < elements.Count; i++) {
                    elements[i].sprite = value > i ? filledSprite : emptySprite;
                    switch (emptySpriteBehaviour)
                    {
                        case EmptySpriteBehaviour.None:
                            break;
                        case EmptySpriteBehaviour.Deactivate:
                            elements[i].gameObject.SetActive(elements[i].sprite != null);
                            break;
                        case EmptySpriteBehaviour.Disable:
                            elements[i].enabled = (elements[i].sprite != null);
                            break;
                        default:
                            throw new ArgumentOutOfRangeException();
                    }
                }
            }
            if (emptyBarToggle != null)
                emptyBarToggle.gameObject.SetActive(value == 0);
            
            RefreshedValue?.Invoke(previousValue, value);
        }
        
        [Serializable]
        public class BarAnimationToggle : IBehaviour<DiscreteBar> {
            public string parameter = "active";
            private DiscreteBar target;
            private Animator[] animators;

            public void Init(DiscreteBar target) {
                this.target = target;
                target.Rebuild += OnRebuild;
                target.RefreshedValue += this.RefreshedValue;
            }
            private void RefreshedValue(int from, int to) {
                for (int i = 0; i < animators.Length; i++)
                {
                    animators[i].SetBool(parameter, to > i);
                }
            }
            private void OnRebuild() {
                animators = target.elements.Select(e => e.GetComponent<Animator>()).ToArray();
            }
        }
    }

}