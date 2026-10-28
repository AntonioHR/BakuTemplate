using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.UI.Focus;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace PointNSheep.BakuEngine.UI
{
    public class ItemElsGroup : MonoBehaviour
    {
        public Transform spawnParentOverride;
        public ItemElement prefab;
        public GameObject dummyPrefab;
        public int minItems;

        public bool reselectOnRespawn = true;
        public bool clearChildrenAtStart = true;

        public float spaceAtEnd = 0;
        public UnityEvent onRespawn;
        
        private Transform SpawnParent => spawnParentOverride == null ? transform : spawnParentOverride;

        private List<ItemElement> elements = new List<ItemElement>();
        private int respawnSelIndex = -1;
        private object[] items;

        public IEnumerable<ItemElement> Elements => elements?.AsReadOnly() ?? Enumerable.Empty<ItemElement>();

        public void SpawnItems(object[] newItems) {
            this.items = newItems;
            RegisterSelectedItem();

            ClearChildren();
            SpawnItemEls();

            if(reselectOnRespawn)
                ReselectAfterRespawn();
            
            LayoutRebuilder.ForceRebuildLayoutImmediate(GetComponent<RectTransform>());
        }

        private void ReselectAfterRespawn()
        {
            if (respawnSelIndex >= 0)
            {
                if (elements.Count > 0)
                {
                    GameObject newSel = elements[Mathf.Min(respawnSelIndex, elements.Count - 1)].gameObject;
                    EventSystem.current.SetSelectedGameObject(newSel);
                }
                else
                {
                    var target = GetComponentInParent<FocusTarget>();
                    if (target != null)
                        target.ReselectFirstTarget();
                }
            }
        }
        private void RegisterSelectedItem()
        {
            var sel = EventSystem.current.currentSelectedGameObject;
            respawnSelIndex = elements.FindIndex((e => e.gameObject == sel));
        }

        private void SpawnItemEls()
        {
            foreach (var item in items)
            {
                var instance = Instantiate(prefab, SpawnParent);
                instance.Setup(item);
                elements.Add(instance);
            }
            for (int i = 0; i < minItems - items.Length; i++)
            {
                Instantiate(dummyPrefab, SpawnParent);
            }

            if (spaceAtEnd > 0)
            {
                var space = new GameObject("[SPACE]", typeof(RectTransform));
                space.transform.parent = SpawnParent;
                space.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, spaceAtEnd);
            }
            LayoutRebuilder.ForceRebuildLayoutImmediate(GetComponent<RectTransform>());
            onRespawn.Invoke();
        }
        private void ClearChildren()
        {
            foreach (Transform child in SpawnParent)
            {
                GameObject obj;
                (obj = child.gameObject).SetActive(false);
                Destroy(obj);
            }
            elements.Clear();
        }
    }
}