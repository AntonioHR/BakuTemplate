using PointNSheep.BakuEngine.BakuActions;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.GameStructure.TitleScreen
{
	public class ModularTitleScreen : MonoBehaviour
	{
		[Inject]
		private TitleScreenExit _exit;

		public BakuActionPreset bakuAction;
		private BakuActionsRunner _runner;

		private void Awake()
		{
			_runner = GetComponent<BakuActionsRunner>();
		}

		private void Start()
		{
			_runner.Run(bakuAction, OnComplete);
		}

		private void OnComplete(bool obj)
		{
			_exit.ContinueToMainMenu();
		}
	}
}