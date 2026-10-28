using UnityEngine;
using Yarn.Unity;
using Zenject;

namespace PointNSheep.Common.Dialogue
{
	public static partial class DialogueCommands
	{
		#region Functions
		//General-------------------------------
		[YarnFunction("distance_between")]
		public static float GetDistance(string objectIdA, string objectIdB)
		{
			var objAPos = _GetDialogueObject(objectIdA).transform.position;
			var objBPos = _GetDialogueObject(objectIdB).transform.position;
			return ((Vector2)(objAPos - objBPos)).magnitude;
		}
		[YarnFunction("object_exists")]
		public static bool ObjectExists(string objectId) {
			return CharProvider.DialogueObjectExists(objectId);
		}
		#endregion
		#region Helpers
		private static IDialogueCharacterProvider _charProvider;

		private static IDialogueCharacterProvider CharProvider => DialogueObjectRepository.Instance;
		//Helpers
		private static DialogueCharacter _GetCharacter(string id) => CharProvider.GetCharacter(id);
		private static DialogueObject _GetDialogueObject(string id) => CharProvider.GetDialogueObject(id);
		#endregion
	}
}