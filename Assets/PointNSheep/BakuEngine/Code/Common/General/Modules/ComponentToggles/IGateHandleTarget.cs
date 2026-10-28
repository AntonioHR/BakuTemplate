using System;

namespace PointNSheep.BakuEngine.ComponentToggles
{
	internal interface IGateHandleTarget
	{
		void Release();
	}
	
	public interface IGate
	{
		bool IsGateOpen { get; }
		void AddBinding(Action<bool> binding);
		void RemoveBinding(Action<bool> binding);
	}
}