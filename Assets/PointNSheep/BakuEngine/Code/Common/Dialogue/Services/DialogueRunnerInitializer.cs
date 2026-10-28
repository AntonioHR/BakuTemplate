using Yarn.Unity;

namespace PointNSheep.Common.Dialogue
{
	public class DialogueRunnerInitializer
	{
		private readonly IYarnVariableStorageSource _variableStorageSource;
		private readonly YarnProject _project;

		public DialogueRunnerInitializer(IYarnVariableStorageSource variableStorageSource, YarnProject project)
		{
			_variableStorageSource = variableStorageSource;
			_project = project;
		}

		public void ConfigureRunner(DialogueRunner runner)
		{
			runner.VariableStorage = _variableStorageSource.Storage;
			runner.SetProject(_project);
		}
	}
}