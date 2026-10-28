using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.Dialogue
{
	public class ToggleDuringCutscene : MonoBehaviour
	{
		[SerializeReference]
		public IToggle[] toggles;
		[Inject]
		private readonly ICutsceneRunner _cutsceneRunner;

		private void Start()
		{
			_cutsceneRunner.CutsceneStarted += OnStart;
			_cutsceneRunner.CutsceneFinished += OnFinish;
			
			if(_cutsceneRunner.IsBusy)
				OnStart();
			else
				OnFinish();
		}

		private void OnDestroy()
		{
			_cutsceneRunner.CutsceneStarted -= OnStart;
			_cutsceneRunner.CutsceneFinished -= OnFinish;
		}

		private void OnStart()
		{
			toggles.SetAllTo(true);
		}
		private void OnFinish()
		{
			toggles.SetAllTo(false);
		}
	}
}