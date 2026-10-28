using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using PointNSheep.BakuEngine.Core;

namespace PointNSheep.BakuEngine.Utils
{
	public static class ReflectionUtils
	{
		public static List<Assembly> GetServiceAssemblies() => GetAssembliesContaining<BakuService>();
		
		public static List<Assembly> GetAssembliesContaining<T>()
		{
			var assemblies = AppDomain.CurrentDomain.GetAssemblies()
				.Where(a =>
					a == typeof(T).Assembly ||
					a.GetReferencedAssemblies().Any(r => r.Name == typeof(T).Assembly.GetName().Name)
				)
				.ToList();
			return assemblies;
		}
		
		public static List<Type> GetConcreteSubtypesOf<T>() => GetAssembliesContaining<T>().GetConcreteSubtypesOf<T>();
		public static List<Type> GetConcreteSubtypesOf<T>(this IEnumerable<Assembly> assemblies) => assemblies
			.SelectMany(a => a
				.GetTypes()
				.Where(t =>
					t.IsClass &&
					!t.IsAbstract &&
					typeof(T).IsAssignableFrom(t))
			)
			.ToList();

	}
}