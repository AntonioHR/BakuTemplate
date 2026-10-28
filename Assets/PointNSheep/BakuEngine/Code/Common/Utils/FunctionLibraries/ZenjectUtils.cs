using System;
using System.Linq;
using System.Reflection;
using PointNSheep.BakuEngine.Core;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.Utils
{
	public static class ZenjectUtils
	{
		public static void BindByBaseTypeAndAttributeSingle<TBase, TAttribute>(this DiContainer container) where TAttribute: Attribute
		{
			var assemblies = ReflectionUtils.GetServiceAssemblies();
			var subType = assemblies.SelectMany(a=>
				a.GetTypes()
					.Where(t => t.IsClass 
					            && !t.IsAbstract 
					            && typeof(TBase).IsAssignableFrom(t)
					            && t.GetCustomAttribute<TAttribute>() != null).ToList()
			);

			Debug.Assert(subType != null);
			var asArray = subType as Type[] ?? subType.ToArray();
			Debug.Log($"Binding all objects of type {nameof(TBase)} with attribute {nameof(TAttribute)}:\n{string.Join('\n', asArray.Select(s=>$"{s.Name}"))}");
			foreach (var t in asArray)
			{
				container.BindInterfacesAndSelfTo(t).AsSingle().NonLazy();	
			}
		}
		
	}
}