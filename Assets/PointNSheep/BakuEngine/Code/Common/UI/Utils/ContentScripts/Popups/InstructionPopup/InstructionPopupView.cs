using System;
using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using Object = UnityEngine.Object;

namespace PointNSheep.BakuEngine.UI {
    public class InstructionPopupView : PopupView
    {
        public Transform contentParent;
        private List<GameObject> contents;
        private int activeIndex;

        public void ShowContent(GameObject[] prefabs) {
            contents = prefabs.Select(p => GameObject.Instantiate(p, contentParent)).ToList();
            activeIndex = 0;
            Show(0);
        }
        private void Show(int index) {
            for (int i = 0; i < contents.Count; i++) {
                contents[i].gameObject.SetActive(i == index);
            }
        }

        public void OnNext() {
            activeIndex++;
            if (activeIndex < contents.Count) {
                Show(activeIndex);
            } else {
                Close();
            }
        }
    }

    [Serializable]
    public class ShowInstructionTrigger : ICallbackTrigger {
        public GameObject[] contents;
        
        public void Fire(Action callback) {
            var popup = PopupUtils.Spawn<InstructionPopupViewController, InstructionPopupView>();
            popup.ShowContent(contents);
            popup.Closed += callback;
        }
    }
}
