

using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace PointNSheep.BakuEngine.Utils
{
	public class RuntimeEditorUtils
	{

		public static void SafeSaveUndo(Object obj, string msg)
		{
			#if UNITY_EDITOR
			Undo.RecordObject(obj, msg);
			#else
			Debug.LogWarning("Undo.RecordObject called in runtime!");
			#endif
		}
		
		public static void FindClosest<T>(MonoBehaviour obj, out T target) where T: Component
		{
			SafeSaveUndo(obj, $"Find Closest {nameof(T)}");
			target = Object.FindObjectsByType<T>(FindObjectsInactive.Exclude, FindObjectsSortMode.None)
				.WithMinValue(t => Vector2.Distance(t.transform.position, obj.transform.position));
		}
		public static void FindClosest<T>(MonoBehaviour obj, Vector3 position, out T target) where T: Component
		{
			SafeSaveUndo(obj, $"Find Closest {nameof(T)}");
			target = Object.FindObjectsByType<T>(FindObjectsInactive.Exclude, FindObjectsSortMode.None)
				.WithMinValue(t => Vector2.Distance(t.transform.position, position));
		}
		
		

		public static T GetOrAddEditorTime<T>(GameObject obj)
		{
#if UNITY_EDITOR
		
			if(obj.GetComponent<T>() == null)
				Undo.AddComponent(obj, typeof(T));
			return obj.GetComponent<T>();
#else
			Debug.LogError("Undo.RecordObject called in runtime!");
			return default;
#endif
		}

	}
}