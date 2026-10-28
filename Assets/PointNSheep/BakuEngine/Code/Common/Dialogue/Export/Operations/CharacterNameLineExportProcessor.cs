using System;
using System.Collections.Generic;
using System.Linq;

namespace PointNSheep.BakuEngine.Dialogue
{
	public class CharacterNameLineExportProcessor : DialogueLineProcessor
	{
		private string _lastCharacter = "";
		private List<string> _languages;
		private List<string> _translationLanguages;

		public CharacterNameLineExportProcessor(DialogueFile file) : base(file)
		{
		}

		public override void Begin()
		{
			//Add a Row
			if(!File.ContainsColumn("Character"))
			{
				File.InsertColumn("Character", 2);
			}
			
			_languages = File.ColumnNames.Skip(2).ToList();
			
			_translationLanguages = _languages.Except(new[] {"English(en)"}).ToList();
		}

		public override void ProcessLine(DialogueLine line)
		{
			//Get Character From Line
			(string character, string newText) = ExtractCharacter(line["English(en)"]);
			if(character!= null)
			{
				line["English(en)"] = newText;
			}
        
			character ??= _lastCharacter;
			_lastCharacter = character;
			line["Character"] = character;


			foreach (var language in _translationLanguages)
			{
				(string c, string t) = ExtractCharacter(line[language]);
				if (c != null)
				{
					line[language] = t;
				}
			}
		}

		public override void Complete()
		{
        
		}


		(string character, string newText) ExtractCharacter(string englishText)
		{
			string character = null;
			string newText = englishText;
			int colonIndex = englishText.IndexOf(':');
			int spaceIndex = englishText.IndexOf(' ');
			if (spaceIndex >= colonIndex && colonIndex > 0)
			{
				character = englishText.Substring(0, colonIndex);
				//+ one extra for the space
				newText = englishText.Substring(colonIndex + 2);
			}
			return (character, newText);
		}
	}
}