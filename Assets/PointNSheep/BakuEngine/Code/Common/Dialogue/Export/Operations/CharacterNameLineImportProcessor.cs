using System;
using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.Utils;

namespace PointNSheep.BakuEngine.Dialogue
{
	public class CharacterNameLineImportProcessor : DialogueLineProcessor
	{
		private List<string> _languages;

		public CharacterNameLineImportProcessor(DialogueFile file) : base(file)
		{
		}

		public override void Begin()
		{
			//Add a Row
			if(!File.ContainsColumn("Character"))
			{
				throw new Exception("Missing 'Character' Row");
			}

			//Skip Key, Id, Character
			_languages = File.ColumnNames.Skip(3).ToList();
		}

		public override void ProcessLine(DialogueLine line)
		{
			//Get Character From Line
			foreach (var language in _languages)
			{
				line[language] = $"{line["Character"]}: {line[language]}";
			}
		}

		public override void Complete()
		{
			File.RemoveColumn("Character");
		}
	}
}