using System;
using System.Linq;
using System.Text.RegularExpressions;
using PointNSheep.BakuEngine.Core;
using UnityEngine;
using Yarn;
using Yarn.Unity;

namespace PointNSheep.Common.Dialogue
{
	[SessionService]
	public class YarnMemoryService : PersistentBakuService<YarnDialogueSaveData>, IYarnVariableAccess, IYarnVariableStorageSource
	{
		private Action _activeDialogueCallback;
		private readonly VariableStorageBehaviour _variableStorage;
		public YarnMemoryService(PersistentModuleParameters<YarnDialogueSaveData> saveParams, VariableStorageBehaviour variableStorage) : base(saveParams)
		{
			_variableStorage = variableStorage;
		}

		public VariableStorageBehaviour Storage => _variableStorage;
		
		#region Lifecycle
		private void Init()
		{
			_variableStorage.SetAllVariables(Save.Floats, Save.Strings, Save.Bools, true);
		}
		#endregion
		#region Save Data
		public override YarnDialogueSaveData GenerateSaveData()
		{
			var tuple =  _variableStorage.GetAllVariables();

			return new YarnDialogueSaveData()
			{
				Bools = tuple.BoolVariables,
				Floats = tuple.FloatVariables,
				Strings = tuple.StringVariables
			};
		}
		#endregion
		#region Yarn Variable Storage
		public void SetBoolVariable(string id, bool value)
		{
			_variableStorage.SetValue(id, value);
		}
		#endregion

	}
}