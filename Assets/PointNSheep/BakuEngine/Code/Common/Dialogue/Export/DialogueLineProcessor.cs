namespace PointNSheep.BakuEngine.Dialogue
{
	public abstract class DialogueLineProcessor
	{
		protected readonly DialogueFile File;

		protected DialogueLineProcessor(DialogueFile file)
		{
			File = file;
		}

		public virtual void Begin(){}
		public abstract void ProcessLine(DialogueLine line);
		public virtual void Complete(){}
		
	}
}