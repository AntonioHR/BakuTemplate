using UnityEngine;
using Yarn.Unity;

namespace PointNSheep
{
	public interface IBlurbRunner
	{
		bool IsBusy { get; }
		Awaitable RunBlurb(string node, bool replaceIfBusy);
		
	}
}