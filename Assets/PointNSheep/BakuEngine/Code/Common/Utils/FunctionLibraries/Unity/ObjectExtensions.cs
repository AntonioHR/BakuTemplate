using UnityEngine;

namespace PointNSheep.BakuEngine.Utils {
    public static class ObjectExtensions {
        
        public static T GetOrAddComponent<T>(this GameObject go) where T : Component
        {
            T comp = go.GetComponent<T>();
            if (!comp)
                comp = go.AddComponent<T>();
            return comp;
        }
        public static T GetOrAddComponent<T>(this Component c) where T : Component
            => c.gameObject.GetOrAddComponent<T>();

        public static int LayerMaskToLayer(this LayerMask mask) {
            return (int) Mathf.Log(mask.value, 2);
        }

        public static GameObject InstantiateDisabled(this GameObject prefab, Transform parent = null, Vector3? pos = null, Quaternion? rotation = null) {
            bool activeSelf = prefab.activeSelf;
            prefab.SetActive(false);

            var instance = Object.Instantiate(prefab, parent);
            if (pos != null) {
                instance.transform.position = pos.Value;
            }
            if (rotation != null) {
                instance.transform.rotation = rotation.Value;
            }
            prefab.SetActive(activeSelf);
            return instance;
        }
        
        public static T InstantiateDisabled<T>(this T prefab, Transform parent = null, Vector3? pos = null, Quaternion? rotation = null) where T: MonoBehaviour{
            bool activeSelf = prefab.gameObject.activeSelf;
            prefab.gameObject.SetActive(false);

            var instance = Object.Instantiate(prefab, parent);
            if (pos != null) {
                instance.transform.position = pos.Value;
            }
            if (rotation != null) {
                instance.transform.rotation = rotation.Value;
            }
            prefab.gameObject.SetActive(activeSelf);
            return instance;
        }
        
        public static GameObject AddChild(this Transform parent, string name, bool placeLocally = false) {
            var result = new GameObject(name);
            result.transform.SetParent(parent);
            if (placeLocally) {
                result.transform.localPosition = Vector3.zero;
                result.transform.localRotation = Quaternion.identity;
                result.transform.localScale = Vector3.one;
            }
            return result;
        }
    }

}
