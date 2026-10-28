using System.Collections.Generic;

namespace PointNSheep.BakuEngine.Dialogue
{
	public enum DialogueProcessMode
	{
		Export,
		Import
	}
	public class DialogueFileProcessor
	{
		private readonly IReadOnlyList<DialogueLineOperation> _operations;
		private readonly string _readPath;
		private readonly string _writePath;
		private readonly DialogueProcessMode _mode;
		
		
		public DialogueFileProcessor(IReadOnlyList<DialogueLineOperation> operations, string readPath, string writePath, DialogueProcessMode mode)
		{
			_operations = operations;
			_readPath = readPath;
			_writePath = writePath;
			_mode = mode;
		}

		public void Run()
		{
			//Open File
			DialogueFile file = new DialogueFile(_readPath, _writePath);
			
			var lineProcessors = BuildProcessors(file);

			foreach (var p in lineProcessors)
			{
				p.Begin();
				foreach(DialogueLine line in file.GetLines())
				{
					p.ProcessLine(line);
				}
				p.Complete();
			}
			file.Save();
		}

		private List<DialogueLineProcessor> BuildProcessors(DialogueFile file)
		{
			List<DialogueLineProcessor> lineProcessors = new List<DialogueLineProcessor>();

			foreach (DialogueLineOperation operation in _operations)
			{
				if (operation == null)
				{
					continue;
				}
 
				DialogueLineProcessor processor = _mode == DialogueProcessMode.Export
					? operation.GetExportProcessor(file)
					: operation.GetImportProcessor(file);
 
				if (processor != null)
				{
					lineProcessors.Add(processor);
				}
			}

			return lineProcessors;
		}
	}
}