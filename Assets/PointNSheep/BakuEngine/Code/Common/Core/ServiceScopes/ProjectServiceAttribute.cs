using System;

namespace PointNSheep.BakuEngine.Core
{
	[AttributeUsage(AttributeTargets.Class, Inherited = false)]
	public sealed class ProjectServiceAttribute : ScopedServiceAttribute
	{
	}
}