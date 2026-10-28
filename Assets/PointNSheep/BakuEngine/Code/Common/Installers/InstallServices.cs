using System;
using System.Linq;
using System.Reflection;
using PointNSheep.BakuEngine.Core;
using PointNSheep.BakuEngine.Fadeout;
using PointNSheep.BakuEngine.UI;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.Installers
{
	public static class InstallServices
	{	
		public static void BindBakuServicesCommon(this DiContainer container)
		{
			container.BindInterfacesAndSelfTo<PopupSpawnService>().AsSingle();
			container.BindInterfacesAndSelfTo<GlobalCanvasService>().AsSingle();
			container.BindInterfacesAndSelfTo<FadeOutOverlayService>().AsSingle();
			
		}

		public static void BindProjectServices(this DiContainer container) =>
			container.BindBakuServicesByTypeWithAttribute<ProjectServiceAttribute>();
		public static void BindSessionServices(this DiContainer container) =>
			container.BindBakuServicesByTypeWithAttribute<SessionServiceAttribute>();
		
		public static void BindBakuServicesByTypeWithAttribute<T>(this DiContainer container) where T: Attribute
		{
			var assemblies = ReflectionUtils.GetServiceAssemblies();
			var serviceTypes = assemblies.SelectMany(a=>
				a.GetTypes()
				.Where(t => t.IsClass 
					&& !t.IsAbstract 
					&& typeof(BakuService).IsAssignableFrom(t)
					&& t.GetCustomAttribute<T>() != null).ToList()
			);

			Debug.Assert(serviceTypes != null);
			Debug.Log($"Binding Baku Services:\n{string.Join('\n', serviceTypes.Select(s=>$"{s.Name}"))}");
			foreach (var serviceType in serviceTypes)
			{
				container.BindInterfacesAndSelfTo(serviceType).AsSingle().NonLazy();	
			}
		}
	}
}