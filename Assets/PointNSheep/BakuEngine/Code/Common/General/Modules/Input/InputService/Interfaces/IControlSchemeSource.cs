using System;

namespace PointNSheep.BakuEngine.Input
{
	public interface IControlSchemeSource
	{
		event Action<ControlSchemeId> ControlSchemeChanged;
		ControlSchemeId ActiveControlScheme { get; }
	}
}