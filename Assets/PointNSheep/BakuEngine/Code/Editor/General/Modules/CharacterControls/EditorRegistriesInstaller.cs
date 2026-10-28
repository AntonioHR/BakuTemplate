using PointNSheep.BakuEngine.CharacterControls.IPlayer;
using PointNSheep.BakuEngine.GameStructure.Data;
using PointNSheep.BakuEngine.GameStructure.Registries;
using UnityEditor;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.Editor.CharacterControls
{
	[InitializeOnLoad]
	public class EditorRegistriesInstaller : EditorStaticInstaller<EditorRegistriesInstaller>
	{
		static EditorRegistriesInstaller()
		{
			Install();
		}
		public override void InstallBindings()
		{
			Container.BindInterfacesAndSelfTo<SingleRegistry<IPlayerCapabilities>>().AsSingle();
			Debug.Log("Installed Editor Registries");
		}
	}
}