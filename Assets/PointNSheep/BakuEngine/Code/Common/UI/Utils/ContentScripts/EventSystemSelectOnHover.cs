using UnityEngine;
using UnityEngine.EventSystems;

namespace PointNSheep.BakuEngine.UI {
    public class EventSystemSelectOnHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler {
        public bool deSelect = true;
        
        public void OnPointerEnter(PointerEventData eventData) {
            EventSystem.current.SetSelectedGameObject(gameObject);
        }

        public void OnPointerExit(PointerEventData eventData) {
            if (deSelect && EventSystem.current.currentSelectedGameObject == gameObject) {
                EventSystem.current.SetSelectedGameObject(null);
            }
        }
    }
}
