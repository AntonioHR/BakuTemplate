// using System;
// using System.Linq;
// using System.Reflection;
// using PointNSheep.BakuEngine.CharacterControls.IPlayer;
// using PointNSheep.BakuEngine.ComponentToggles;
// using PointNSheep.BakuEngine.GameStructure.Data;
// using UnityEditor;
// using UnityEngine;
// using Zenject;
//
// public class PlayerCapabilitiesDebugController : IGuiRenderable
// {
// 	private readonly IRegistry<IPlayerCapabilities> _capabilities;
// 	private IPlayerCapabilities _currentCapabilities;
// 	private PropertyInfo[] _gateProperties;
//
// 	public PlayerCapabilitiesDebugController(IRegistry<IPlayerCapabilities> capabilities)
// 	{
// 		_capabilities = capabilities;
//
// 		RefreshProperties();
// 	}
//
// 	private void RefreshProperties()
// 	{
// 		if (_currentCapabilities == _capabilities.Current)
// 			return;
// 		
// 		_currentCapabilities = _capabilities.Current;
// 		if (_currentCapabilities == null)
// 			_gateProperties = Array.Empty<PropertyInfo>();
// 		else
// 		{
// 			_gateProperties = _capabilities.Current.GetType()
// 				.GetProperties(BindingFlags.Public | BindingFlags.Instance)
// 				.Where(p => typeof(EnableGate).IsAssignableFrom(p.PropertyType))
// 				.ToArray();
// 		}
// 	}
//
// 	public void GuiRender()
// 	{
// 		RefreshProperties();
// 		
// 		GUILayout.Label("Player Capabilities", EditorStyles.boldLabel);
// 		GUILayout.Space(6);
//
// 		if (_gateProperties.Length == 0)
// 		{
// 			GUILayout.Label("No EnableGate properties found.");
// 			return;
// 		}
//
// 		foreach (var prop in _gateProperties)
// 		{
// 			var gate = (EnableGate)prop.GetValue(_capabilities);
// 			if (gate == null)
// 				continue;
//
// 			DrawGate(prop.Name, gate);
// 		}
// 	}
//
// 	private void DrawGate(string name, EnableGate gate)
// 	{
// 		using (new GUILayout.VerticalScope(EditorStyles.helpBox))
// 		{
// 			GUILayout.Label(name, EditorStyles.boldLabel);
//
// 			using (new GUILayout.HorizontalScope())
// 			{
// 				var oldColor = GUI.color;
// 				GUI.color = gate.IsEnabled ? Color.green : Color.red;
//
// 				GUILayout.Label(
// 					gate.IsEnabled ? "ENABLED" : "DISABLED",
// 					GUILayout.Width(80)
// 				);
//
// 				GUI.color = oldColor;
//
// 				GUILayout.Label($"Blocks: {gate.BlockCount}");
// 			}
// 		}
// 	}
// }