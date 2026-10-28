using System;
using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.Debugging;
using UnityEngine;
using Zenject;

namespace PointNSheep.Common.Dialogue
{
	public class DialogueObjectRepository : IDialogueObjectRepository, IDialogueCharacterProvider, IDisposable
	{
		private readonly Dictionary<string, DialogueObject> _dialogueObjects = new Dictionary<string, DialogueObject>();

		public static DialogueObjectRepository Instance { get; private set; }

		[Inject]
		private void Init()
		{
			Instance = this;
		}

		public void Dispose()
		{
			Debug.Assert(Instance == this);
			Instance = null;
		}
		public void RegisterDialogueObject(DialogueObject dialogueObject, string id)
		{
			if (_dialogueObjects.TryGetValue(id, out var o))
			{
				PnSDebugging.Assert(false, $"Dialogue Object already registered with id {_dialogueObjects}", o, "Dialogue");
				return;
			}  
			Debug.Log($"Registering Dialogue Object {id}");
			_dialogueObjects.Add(id, dialogueObject);
		}
		public void RemoveDialogueObject(string id)
		{
			if (!_dialogueObjects.ContainsKey(id))
			{
				PnSDebugging.Assert(false, $"Object not found with id {_dialogueObjects}"); 
			}  
			_dialogueObjects.Remove(id);
		}
		
		public bool TryGetCharacter(string characterId, out DialogueCharacter character)
		{
			character = null;
			if (string.IsNullOrEmpty(characterId))
			{
				return false;
			}
			if (_dialogueObjects.TryGetValue(characterId, out var o))
			{
				character = o as DialogueCharacter;
			}

			return character != null;
		}

		public DialogueCharacter GetFallbackCharacter()
		{
			return _dialogueObjects.Select(kvp=>kvp.Value).OfType<DialogueCharacter>().FirstOrDefault();
		}

		public DialogueCharacter GetCharacter(string characterId)
		{
			PnSDebugging.Assert(_dialogueObjects.ContainsKey(characterId),  $"No Character Registered with Id {characterId}");   
			var obj = _dialogueObjects[characterId];
			Debug.Assert(obj is DialogueCharacter, $"{characterId} is not a character");
			return obj as DialogueCharacter;
		}
		public DialogueObject GetDialogueObject(string eventId)
		{
			PnSDebugging.Assert(_dialogueObjects.ContainsKey(eventId), $"No Dialogue Object Registered with Id {eventId}");
			return _dialogueObjects[eventId];
		}
		public bool DialogueObjectExists(string objectId) {
			return _dialogueObjects.ContainsKey(objectId);
		}
	}
}