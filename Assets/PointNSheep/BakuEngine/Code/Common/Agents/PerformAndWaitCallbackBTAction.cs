using System;
using CleverCrow.Fluid.BTs.Tasks;
using CleverCrow.Fluid.BTs.Tasks.Actions;

namespace PointNSheep.BakuEngine.Agents
{
	public class PerformAndWaitCallbackBTAction : ActionBase {
		
		private bool _completed = true;
		private readonly Action<Action> _callbackAction;
		private object _instanceObj;

		public PerformAndWaitCallbackBTAction(Action<Action> callbackAction)
		{
			_callbackAction = callbackAction;
		}

		protected override void OnStart()
		{
			_completed = false;
			_instanceObj = new object();
			var obj = new object();
			_instanceObj = obj;
			_callbackAction?.Invoke(() =>
			{
				if (_instanceObj == obj)
					_completed = true;
			});
		}

		protected override void OnExit()
		{
		}

		protected override TaskStatus OnUpdate ()
		{
			if(_completed)
				return TaskStatus.Success;


			return TaskStatus.Continue;
		}
	}
}