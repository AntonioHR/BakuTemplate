using Yarn.Unity;

namespace PointNSheep.Common.Dialogue
{
	public interface IYarnVariableAccess
	{
		void SetBoolVariable(string varId, bool invert);
	}

	public interface IYarnVariableStorageSource
	{
		VariableStorageBehaviour Storage { get; }
	}
}