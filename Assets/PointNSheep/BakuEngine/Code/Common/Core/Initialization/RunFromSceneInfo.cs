using TriInspector;
using UnityEngine;

namespace PointNSheep.BakuEngine.Core.Initialization
{
	public abstract class RunFromSceneInfo : MonoBehaviour
	{
		public abstract void Register();
	}

	public abstract class RunFromSceneInfo<T> : RunFromSceneInfo where T: RunFromSceneInfoData
	{
		public static string RunScene { get; private set; }
		public static T DataInstance { get; private set; }
		[HideLabel]
		[InlineProperty]
		public T data;

		public override void Register()
		{
			RunScene = gameObject.scene.name;
			DataInstance = data;
		}
	}
}