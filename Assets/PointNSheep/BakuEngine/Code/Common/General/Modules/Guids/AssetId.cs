using UnityEditor;
using UnityEngine;

namespace PointNSheep.BakuEngine.Guids
{
    public static class AssetId
    {
        public static void TryGetAssetGUID(this ScriptableObject asset, ref string id)
        {
#if UNITY_EDITOR
            if (AssetDatabase.TryGetGUIDAndLocalFileIdentifier(asset, out string guid, out long localid))
            {
                id = guid;
                return;
            }
#endif
        }
    }
}