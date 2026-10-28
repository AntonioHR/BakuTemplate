using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace BakuEngine.Vfx
{
	public class PriorityEffect<T>
	{
		public PriorityEffect(T element, int priority, bool canInterrupt)
		{
			Element = element;
			Priority = priority;
			CanInterrupt = canInterrupt;
		}
		public int Priority { get; private set; }
		public bool CanInterrupt { get; private set; }
		public bool Running => _running;

		private readonly Timer _creationTimer = Timer.CreateAndStart();
		private readonly Timer _runTimer = Timer.CreateStopped();
		public T Element;
		private bool _running;

		public float TimeSinceCreation => _creationTimer.ElapsedSeconds;
		public float TimeRunning => _runTimer.ElapsedSeconds;

		public void Run()
		{
			_runTimer.Restart();
			_running = true;
		}

		public void Stop(bool cancel)
		{
			if (!_running)
			{
				Debug.LogWarning($"Request already cancelled. Ignoring");
				return;
			}
			_running = false;
			_runTimer.Pause();
			if(cancel)
				OnCancel();
		}

		public void Pause()
		{
			Stop(cancel:false);
		}

		protected virtual void OnCancel(){}
	}
}