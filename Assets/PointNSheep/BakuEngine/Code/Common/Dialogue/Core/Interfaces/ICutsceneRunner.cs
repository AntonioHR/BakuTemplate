using System;
using UnityEngine;

namespace PointNSheep
{
	public interface ICutsceneRunner
	{
		event Action CutsceneStarted;
		event Action CutsceneFinished;
		bool IsBusy { get; }
		Awaitable StartNodeAsCutscene(string node);
	}
}