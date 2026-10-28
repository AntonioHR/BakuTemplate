using System.Collections.Generic;
using PointNSheep.BakuEngine.GameStructure.Data;
using PointNSheep.BakuEngine.GameStructure.Registries;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.CharacterControls.IPlayer
{
	public class PlayerCapabilitiesInstaller : Installer
	{
		public override void InstallBindings()
		{
			Container.BindInterfacesAndSelfTo<PlayerCapabilities>().AsSingle();
			Container.Bind<PlayerCapabilitiesBinder>().AsSingle().NonLazy();
			RegistratorInstaller<IPlayerCapabilities>.Install(Container, true);
		}
	}
}