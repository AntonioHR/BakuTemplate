using System;
using PointNSheep.BakuEngine.CharacterControls.IPlayer;
using PointNSheep.BakuEngine.ComponentToggles;
using PointNSheep.BakuEngine.Debugging;
using UnityEngine;
using Zenject;
using Object = UnityEngine.Object;

namespace PointNSheep.BakuEngine.Dialogue
{
	public class DisablePlayerControlsDuringCutscenes : IDisposable
	{
		private readonly ICutsceneRunner _cutsceneRunner;
		private readonly IPlayerCapabilities _playerCapabilities;
		private GateHandle _token;

		public DisablePlayerControlsDuringCutscenes(ICutsceneRunner cutsceneRunner, IPlayerCapabilities playerCapabilities)
		{
			_cutsceneRunner = cutsceneRunner;
			_playerCapabilities = playerCapabilities;
		}

		[Inject]
		public void Init()
		{
			_cutsceneRunner.CutsceneStarted += OnStart;
			_cutsceneRunner.CutsceneFinished += OnFinish;
			PnSDebugging.Log("Player Controls Disabled During Cutscenes", category: "Initialization");
		}
		public void Dispose()
		{
			_cutsceneRunner.CutsceneStarted -= OnStart;
			_cutsceneRunner.CutsceneFinished -= OnFinish;
		}
		private void OnStart()
		{
			Debug.Assert(_token == null, "Already started!");
			Debug.Log($"Disabling Player General Controls");
			_token = _playerCapabilities.GeneralControl.AcquireBlock();
		}
		private void OnFinish()
		{
			Debug.Assert(_token != null, "Not started yet!");
			Debug.Log($"Re enabling Player General Controls");
			_token.Dispose();
			_token = null;
		}
	}
}