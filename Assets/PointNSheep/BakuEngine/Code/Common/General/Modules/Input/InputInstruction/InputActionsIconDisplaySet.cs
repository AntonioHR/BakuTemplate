using System;
using PointNSheep.BakuEngine.Utils;
using TMPro;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.DualShock;
#if STEAMWORKS_NET
using PointNSheep.SteamIntegration;
#endif

namespace PointNSheep.BakuEngine.Input
{
    using InputIconDict = GenericDictionary<InputActionReference, Sprite>;

    [CreateAssetMenu(menuName = "Bloodless/Input/Input Display - Icon Set")]
    public class InputActionsIconDisplaySet : InputActionsDisplaySetBase
    {
        [SerializeField] private InputIconDict icons;
        [SerializeField] private GenericDictionary<RuntimePlatform, InputIconDict> platformIcons;
        [SerializeField] private TMP_SpriteAsset xboxSeriesSpriteButtons;
        [SerializeField] private TMP_SpriteAsset switchSpriteButtons;
        [SerializeField] private TMP_SpriteAsset pS5SpriteButtons;

        private const bool UseSwitchGamepadIconsOnSteamFeatureFlag = false;

        private void OnValidate()
        {
            var baseIconsAmount = icons.Count;
            var platforms = (RuntimePlatform[])Enum.GetValues(typeof(RuntimePlatform));

            foreach (var iconSet in platformIcons)
            {
                foreach (var platform in platforms)
                {
                    if (iconSet.Key == platform)
                        Assert.AreEqual(baseIconsAmount, iconSet.Value.Count, $"{iconSet.Key} is missing an Action.");
                }
            }
        }

        protected override bool TryPerformSetup(InputInstructionElement element)
        {
            var gamepadKey = RuntimePlatform.WindowsPlayer;

            if (Application.isConsolePlatform)
            {
                gamepadKey = Application.platform;
            }
            else if (Gamepad.current != null)
            {
                SetTMPSpriteAsset(Gamepad.current);
                gamepadKey = GetGamepadParentPlatform(Gamepad.current);
            }

            if (!platformIcons.TryGetValue(gamepadKey, out var iconDict))
                iconDict = icons;

            if (!iconDict.TryGetValue(element.InputActionRef, out var sprite))
                return false;

            element.SetupAction(sprite);

            return true;
        }

        private void SetTMPSpriteAsset(InputControl current)
        {
            if (IsPlayStationGamepad(current))
                TMP_Settings.defaultSpriteAsset = pS5SpriteButtons;
            else if (IsSwitchGamepad(current))
                TMP_Settings.defaultSpriteAsset = switchSpriteButtons;
            else
                TMP_Settings.defaultSpriteAsset = xboxSeriesSpriteButtons;
        }

        private static RuntimePlatform GetGamepadParentPlatform(InputControl gamepad)
        {
            if (IsPlayStationGamepad(gamepad))
                return RuntimePlatform.PS5;

            if (IsSwitchGamepad(gamepad))
                return RuntimePlatform.Switch;

            return RuntimePlatform.GameCoreXboxSeries;
        }

        private static bool IsSwitchGamepad(InputControl gamepad)
        {
            return IsConnectedThroughSteamInput()
#if UNITY_EDITOR || UNITY_STANDALONE_WIN || UNITY_STANDALONE_OSX || UNITY_WSA
                   || gamepad is UnityEngine.InputSystem.Switch.SwitchProControllerHID
#endif
                   ;

            static bool IsConnectedThroughSteamInput()
                =>
#if STEAMWORKS_NET
                    UseSwitchGamepadIconsOnSteamFeatureFlag &&
                    SteamIntegrationManager.Instance.GetControllerParentPlatform() == RuntimePlatform.Switch;
#else
                    false;
#endif
        }

        private static bool IsPlayStationGamepad(InputControl gamepad)
        {
            return gamepad is DualShockGamepad || IsConnectedThroughSteamInput() || IsPS5Gamepad(gamepad) ||
                   IsPS4Gamepad(gamepad);

            static bool IsConnectedThroughSteamInput()
                =>
#if STEAMWORKS_NET
                    SteamIntegrationManager.Instance.GetControllerParentPlatform() == RuntimePlatform.PS5;
#else
                    false;
#endif

            static bool IsPS5Gamepad(InputControl gamepad)
                => gamepad.name.Equals("DualSenseGamepadPC", StringComparison.InvariantCulture) ||
                   gamepad.displayName.Contains("DualSense", StringComparison.InvariantCulture) ||
                   gamepad.displayName.Contains("PS5 Controller", StringComparison.InvariantCulture);

            static bool IsPS4Gamepad(InputControl gamepad)
                => gamepad.name.Equals("DualShock4GamepadHID", StringComparison.InvariantCulture) ||
                   gamepad.displayName.Contains("DualShock", StringComparison.InvariantCulture) ||
                   gamepad.displayName.Contains("PS4 Controller", StringComparison.InvariantCulture);
        }
    }
}