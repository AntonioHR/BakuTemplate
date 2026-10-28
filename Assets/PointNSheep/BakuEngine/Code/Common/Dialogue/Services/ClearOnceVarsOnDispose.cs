using System;
using PointNSheep.BakuEngine.Debugging;
using PointNSheep.Common.Dialogue;

namespace PointNSheep.BakuEngine.Dialogue.Installers
{
	public class ClearOnceVarsOnDispose : IDisposable
	{
		private readonly IYarnVariableStorageSource _variableStorageSource;

		public ClearOnceVarsOnDispose(IYarnVariableStorageSource variableStorageSource)
		{
			_variableStorageSource = variableStorageSource;
		}

		public void Dispose()
		{
			PnSDebugging.Log($"Cleared Once Vars", category:"Dialogue");
			_variableStorageSource.Storage.ClearOnceVars();
			_variableStorageSource.Storage.ClearViewCountVars();
		}
	}
}