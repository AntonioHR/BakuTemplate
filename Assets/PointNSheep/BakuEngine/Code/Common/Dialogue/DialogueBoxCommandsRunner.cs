using System;
using System.Collections;
using System.Linq;
using PointNSheep.BakuEngine.Debugging;
using UnityEngine;
using Yarn.Unity;
using Zenject;

namespace PointNSheep.Common.Dialogue
{
	public class DialogueBoxCommandsRunner : IDisposable
	{
		private readonly IDialogueBox _box;
		private readonly IDialogueCharacterProvider _characterProvider;
		private readonly ICharacterAllocationHandler _allocationHandler;
		private readonly DialogueRunner _dialogueRunner;

		public DialogueBoxCommandsRunner(IDialogueBox box, IDialogueCharacterProvider characterProvider, DialogueRunner dialogueRunner, ICharacterAllocationHandler allocationHandler)
		{
			_box = box;
			_characterProvider = characterProvider;
			_dialogueRunner = dialogueRunner;
			_allocationHandler = allocationHandler;
		}

		[Inject]
		private void Init()
		{
			_dialogueRunner.AddCommandHandler("close_box_instant", CloseDialogBoxInstant);
			_dialogueRunner.AddCommandHandler("close_box", CloseDialogBox);
			// _dialogueRunner.AddCommandHandler<bool>("set_write_by_word", SetToWriteByWord);
			_dialogueRunner.AddCommandHandler<string, string, float, string, string>("move", MoveCharacter);
			_dialogueRunner.AddCommandHandler<string, float, float, float, string, string>("move_offset", MoveCharacterOffset);
			_dialogueRunner.AddCommandHandler<string, float, float, float, string, string>("move_offset_free", MoveCharacterOffsetNonInterrupting);
			_dialogueRunner.AddCommandHandler<string, string, float, string, string>("move_free", MoveCharacterNonInterrupting);
			_dialogueRunner.AddCommandHandler<string, string, string, float, string, string>("move_to_closest", MoveCharacterToClosest);
			_dialogueRunner.AddCommandHandler<string, string, string, float, string, string>("move_to_closest_free", MoveCharacterToClosestNonInterrupting);
		}

		public void Dispose()
		{
			_dialogueRunner.RemoveCommandHandler("close_box_instant");
			_dialogueRunner.RemoveCommandHandler("close_box");
			// _dialogueRunner.RemoveCommandHandler("set_write_by_word");
			_dialogueRunner.RemoveCommandHandler("move_free");
			_dialogueRunner.RemoveCommandHandler("move");
			_dialogueRunner.RemoveCommandHandler("move_to_closest");
			_dialogueRunner.RemoveCommandHandler("move_to_closest_free");
		}
		private DialogueCharacter _GetCharacter(string id) => _characterProvider.GetCharacter(id);

		private void CloseDialogBoxInstant()
		{
			_box.HideInstant();
		}
		private void CloseDialogBox()
		{
			_box.Hide().Forget();
		}
		
		//Character Movement
		        //Movement

        private IEnumerator MoveCharacterOffset(string charId, float x, float y, float speed = 0, string animation = null, string p1 = "")
        {
	        PnSDebugging.Log($"Triggered Character Movement for char {charId}", category:"Dialogue");
	        //Always do a wait before a new movement
	        yield return DialogueCommands.WaitMovement(charId);
    
	        string[] parameters = new string[] { p1 };
	        bool flip = parameters.Any(s => s == "-f" || s == "-flip");

	        bool finished = false;
	        var character = _GetCharacter(charId);
	        var targetPos = character.transform.position + new Vector3(x, y, 0);
	        character.MoveToPosition(targetPos, () => finished = true, speed > 0 ? speed : null, flip, animation);

	        _allocationHandler.SetCharBusy(character, _dialogueRunner);

	        yield return new WaitUntil(() => finished);
        }
        private IEnumerator MoveCharacterOffsetNonInterrupting(string charId, float x, float y, float speed = 0, string animation = null, string p1 = "")
        {
	        PnSDebugging.Log($"Triggered Character Movement for char {charId}", category:"Dialogue");
	        //Always do a wait before a new movement
	        yield return DialogueCommands.WaitMovement(charId);
    
	        string[] parameters = new string[] { p1 };
	        bool flip = parameters.Any(s => s == "-f" || s == "-flip");

	        var character = _GetCharacter(charId);
	        var targetPos = character.transform.position + new Vector3(x, y, 0);
	        character.MoveToPosition(targetPos, null, speed > 0 ? speed : null, flip, animation);

	        _allocationHandler.SetCharBusy(character, _dialogueRunner);
        }
        private IEnumerator MoveCharacterNonInterrupting(string charId, string targetId, float speed = 0, string animation = null, string p1 = "")
        {
            //Always do a wait before a new movement
            yield return DialogueCommands.WaitMovement(charId);
        
            string[] parameters = new string[] { animation, p1 };
            bool flip = parameters.Any(s => s == "-f" || s == "-flip");
        
        
            var character = _GetCharacter(charId);
        
            character.MoveToObject(_characterProvider.GetDialogueObject(targetId), null, speed > 0 ? speed : null, flip, animation);
            _allocationHandler.SetCharBusy(character, _dialogueRunner);
        }
        private IEnumerator MoveCharacter(string charId, string targetId, float speed = 0, string animation = null, string p1 = "")
        {
	        PnSDebugging.Log($"Triggered Character Movement for char {charId}", category:"Dialogue");
            //Always do a wait before a new movement
            yield return DialogueCommands.WaitMovement(charId);
            
            string[] parameters = new string[] { p1 };
            bool flip = parameters.Any(s => s == "-f" || s == "-flip");
        
            bool finished = false;
            var character = _GetCharacter(charId);
            character.MoveToObject(_characterProvider.GetDialogueObject(targetId), () => finished = true, speed > 0 ? speed : null, flip, animation);
        
            _allocationHandler.SetCharBusy(character, _dialogueRunner);
        
            yield return new WaitUntil(() => finished);
        }
        
        
        
        private IEnumerator MoveCharacterToClosest(string charId, string targetId1, string targetId2, float speed = 0,
            string animation = null, string p1 = "")
        {
            var target = DialogueCommands.GetClosestObjectId(charId, targetId1, targetId2);
        
            return MoveCharacter(charId, target, speed, animation, p1);
        }
        private IEnumerator MoveCharacterToClosestNonInterrupting(string charId, string targetId1, string targetId2, float speed = 0,
            string animation = null, string p1 = "")
        {
            var target = DialogueCommands.GetClosestObjectId(charId, targetId1, targetId2);
        
            return MoveCharacterNonInterrupting(charId, target, speed, animation, p1);
        }
	}
}