using System.Collections.Generic;
using PointNSheep.BakuEngine.CharacterControls.IPlayer;
using PointNSheep.BakuEngine.ComponentToggles;
using PointNSheep.BakuEngine.GameStructure.Data;
using PointNSheep.BakuEngine.GameStructure.Registries;
using UnityEditor;
using UnityEngine;
using Zenject;

public class PlayerCapabilitiesDebugWindow : ZenjectEditorWindow
{
	[Inject]
	private SingleRegistry<IPlayerCapabilities> _playerCapabilities;
	private Dictionary<string, GateHandle> _disableHandles = new Dictionary<string, GateHandle>();
	
	[MenuItem("BakuEngine/Debug/Player Capabilities")]
	public static PlayerCapabilitiesDebugWindow GetOrCreateWindow()
	{
		var window = GetWindow<PlayerCapabilitiesDebugWindow>();
		window.titleContent = new GUIContent("Player Capabilities");
		return window;
	}

	public override void OnGUI()
	{
		base.OnGUI();
		if (_playerCapabilities.Current == null)
		{
			EditorGUILayout.LabelField("No Player Capabilities");
		}
		else
		{
			EditorGUILayout.LabelField("Found Player Capabilities");
			DrawGate(nameof(_playerCapabilities.Current.GeneralControl), _playerCapabilities.Current.GeneralControl);
			DrawGate(nameof(_playerCapabilities.Current.ActionsControl), _playerCapabilities.Current.ActionsControl);
			DrawGate(nameof(_playerCapabilities.Current.MovementControl), _playerCapabilities.Current.MovementControl);
		}
	}

	public override void InstallBindings()
	{
		// Container.BindInterfacesTo<PlayerCapabilitiesDebugController>()
		// 	.AsSingle();
	}
	
	private void DrawGate(string gateName, BlockGate gate)
	{
		_disableHandles.TryAdd(gateName, null);

		using (new GUILayout.VerticalScope(EditorStyles.helpBox))
		{
			GUILayout.Label(gateName, EditorStyles.boldLabel);

			using (new GUILayout.HorizontalScope())
			{
				var oldColor = GUI.color;
				GUI.color = gate.IsFree ? Color.green : Color.red;

				GUILayout.Label(
					gate.IsFree ? "ENABLED" : "DISABLED",
					GUILayout.Width(80)
				);

				GUI.color = oldColor;

				GUILayout.Label($"Blocks: {gate.BlockCount}");
				if (_disableHandles[gateName] == null)
				{
					if (GUILayout.Button($"Add Disable"))
					{
						_disableHandles[gateName] = gate.AcquireBlock();
					}
				}
				else
				{
					if (GUILayout.Button($"Remove Disable"))
					{
						_disableHandles[gateName].Dispose();
						_disableHandles[gateName] = null;
					}
				}
			}
		}
	}
}