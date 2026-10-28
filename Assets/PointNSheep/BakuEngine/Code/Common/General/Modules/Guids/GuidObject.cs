using UnityEngine;

namespace PointNSheep.BakuEngine.Guids
{
    public class GuidObject : MonoBehaviour
    {
        [HideInInspector] public string objID;

        private void OnValidate()
        {
            GameObject go = gameObject;
            Debug.Assert(!string.IsNullOrEmpty(objID) || go.scene.rootCount == 0, go);
        }
    }
}