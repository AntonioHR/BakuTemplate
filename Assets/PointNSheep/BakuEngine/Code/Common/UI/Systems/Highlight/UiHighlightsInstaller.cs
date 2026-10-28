using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.UI.Highlight
{
	[CreateAssetMenu(menuName = "BakuEngine/Installers/UI/Ui Highlights")]
	public class UiHighlightsInstaller : ScriptableObjectInstaller
	{
		[SerializeField] private UiHighlighter.Setup setup;
		public override void InstallBindings()
		{
			Container.BindInterfacesAndSelfTo<UiHighlighter>().AsSingle().WithArguments(setup);
		}
	}
}