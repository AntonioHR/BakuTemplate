using PointNSheep.Common.Dialogue;
using TMPro;
using UnityEngine;

namespace PointNSheep.BakuEngine.Dialogue.Core.UI.DialoguePresenters
{
	public class CharacterLabel : MonoBehaviour
	{
		public GameObject root;
		public TextMeshProUGUI text;

		public void SetCharacter(DialogueCharacter character)
		{
			text.text = character.LocalizedName;
			
			SetShown(!character.nameHidden);
		}
		
		public void Show()
		{
			SetShown(true);
		}

		public void Hide()
		{
			SetShown(false);
		}
		
		private void SetShown(bool b)
		{
			root.SetActive(b);
		}
	}
}