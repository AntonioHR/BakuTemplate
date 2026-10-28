using System.Collections.Generic;
using System.Linq;
using Yarn.Unity;

namespace PointNSheep.Common.Dialogue
{
	public class CharacterAllocationHandler : ICharacterAllocationHandler
	{
		
		private readonly Dictionary<DialogueRunner, HashSet<DialogueCharacter>> _busyCharsByRunner = new();
		public void SetCharBusy(DialogueCharacter character, DialogueRunner key)
		{
			if (!_busyCharsByRunner.Values.Any(s=>s.Contains(character)))
			{
				character.SetBusy(true);
				if(!_busyCharsByRunner.ContainsKey(key))
					_busyCharsByRunner.Add(key, new HashSet<DialogueCharacter>());
				_busyCharsByRunner[key].Add(character);
			}
		}
		public void ClearBusyChars(DialogueRunner key)
		{	
			if(!_busyCharsByRunner.TryGetValue(key, out var runner))
				return;
			foreach (var character in runner)
			{
				character.SetBusy(false);
			}
			runner.Clear();
		}
	}
}