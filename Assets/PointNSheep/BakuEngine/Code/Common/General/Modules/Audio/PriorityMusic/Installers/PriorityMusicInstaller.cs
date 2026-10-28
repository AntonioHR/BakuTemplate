using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.Audio.PriorityMusic
{
	public class PriorityMusicInstaller : Installer
	{
		public override void InstallBindings()
		{
			Container.BindInterfacesAndSelfTo<MusicRequestSlot>().AsSingle();
			Container.BindInterfacesAndSelfTo<PriorityMusicPlayer>().AsSingle();
		}
	}
}