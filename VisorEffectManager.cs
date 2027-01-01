using System;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using BepInEx.Unity.IL2CPP.Configuration;
using UnityEngine;
using VisorEffectManager.Patches;

namespace VisorEffectManager
{
    [BepInPlugin("com.jero.visoreffectmanager", "VisorEffectManager", "2.0.1")]
    [BepInDependency("com.sptushonka.core")]
    public class VisorEffectManager : BasePlugin
    {
        internal static ManualLogSource LogSource;

        private const string MainSectionName = "Face Shield Settings";
        private const string KeyboardSectionName = "Keyboard Shortcuts";

        // Configurações para cada textura
        internal static ConfigEntry<bool> RemoveGlassDamage;
        internal static ConfigEntry<bool> RemoveScratches;
        internal static ConfigEntry<bool> RemoveBlur;
        internal static ConfigEntry<bool> RemoveDistortion;

        // Configurações de teclas de atalho
        internal static ConfigEntry<KeyboardShortcut> HotkeyGlassDamage;
        internal static ConfigEntry<KeyboardShortcut> HotkeyScratches;
        internal static ConfigEntry<KeyboardShortcut> HotkeyBlur;
        internal static ConfigEntry<KeyboardShortcut> HotkeyDistortion;

        public override void Load()
        {
            LogSource = Log;
            LogSource.LogInfo("VisorEffectManager: Initializing...");

            InitConfiguration();
            new FaceShieldMaskPatch().Enable();
            new FaceShieldPatch().Enable();
            AddComponent<VisorHotkeyBehaviour>();

            LogSource.LogInfo("VisorEffectManager: Initialization complete");
            LogKeyboardShortcuts();
        }

        private void LogKeyboardShortcuts()
        {
            LogSource.LogInfo("VisorEffectManager: Keyboard shortcuts configured:");
            LogSource.LogInfo($"  Glass Damage: {HotkeyGlassDamage.Value}");
            LogSource.LogInfo($"  Scratches: {HotkeyScratches.Value}");
            LogSource.LogInfo($"  Blur: {HotkeyBlur.Value}");
            LogSource.LogInfo($"  Distortion: {HotkeyDistortion.Value}");
        }

        internal static void ToggleSetting(ConfigEntry<bool> setting, string settingName)
        {
            if (setting == null)
            {
                return;
            }

            try
            {
                bool newValue = !setting.Value;
                setting.Value = newValue;

                LogSource.LogInfo($"VisorEffectManager: {settingName} {(newValue ? "enabled" : "disabled")} via keyboard shortcut");
            }
            catch (Exception ex)
            {
                LogSource.LogError($"VisorEffectManager: Error toggling {settingName} - {ex.Message}");
            }
        }

        private void InitConfiguration()
        {
            // Configurações de texturas
            RemoveGlassDamage = Config.Bind(
                MainSectionName,
                "1. Remove Glass Damage",
                true,
                "Remove damage texture from visors.");

            RemoveScratches = Config.Bind(
                MainSectionName,
                "2. Remove Scratches",
                true,
                "Remove scratches texture from visors.");

            RemoveBlur = Config.Bind(
                MainSectionName,
                "3. Remove Blur",
                true,
                "Remove blur effect from visors.");

            RemoveDistortion = Config.Bind(
                MainSectionName,
                "4. Remove Distortion",
                true,
                "Remove distortion effect from visors.");

            // Configurações de teclas de atalho
            HotkeyGlassDamage = Config.Bind(
                KeyboardSectionName,
                "1. Hotkey - Glass Damage",
                new KeyboardShortcut(KeyCode.Alpha1, KeyCode.RightControl),
                "Keyboard shortcut to toggle Glass Damage removal.");

            HotkeyScratches = Config.Bind(
                KeyboardSectionName,
                "2. Hotkey - Scratches",
                new KeyboardShortcut(KeyCode.Alpha2, KeyCode.RightControl),
                "Keyboard shortcut to toggle Scratches removal.");

            HotkeyBlur = Config.Bind(
                KeyboardSectionName,
                "3. Hotkey - Blur",
                new KeyboardShortcut(KeyCode.Alpha3, KeyCode.RightControl),
                "Keyboard shortcut to toggle Blur removal.");

            HotkeyDistortion = Config.Bind(
                KeyboardSectionName,
                "4. Hotkey - Distortion",
                new KeyboardShortcut(KeyCode.Alpha4, KeyCode.RightControl),
                "Keyboard shortcut to toggle Distortion removal.");

            LogSource.LogInfo("VisorEffectManager: Configuration initialized with default values (all enabled)");
        }
    }

    internal class VisorHotkeyBehaviour : MonoBehaviour
    {
        public VisorHotkeyBehaviour(IntPtr pointer) : base(pointer)
        {
        }

        private void Update()
        {
            if (VisorEffectManager.HotkeyGlassDamage.Value.IsDown())
            {
                VisorEffectManager.ToggleSetting(VisorEffectManager.RemoveGlassDamage, "Glass Damage");
            }
            else if (VisorEffectManager.HotkeyScratches.Value.IsDown())
            {
                VisorEffectManager.ToggleSetting(VisorEffectManager.RemoveScratches, "Scratches");
            }
            else if (VisorEffectManager.HotkeyBlur.Value.IsDown())
            {
                VisorEffectManager.ToggleSetting(VisorEffectManager.RemoveBlur, "Blur");
            }
            else if (VisorEffectManager.HotkeyDistortion.Value.IsDown())
            {
                VisorEffectManager.ToggleSetting(VisorEffectManager.RemoveDistortion, "Distortion");
            }
        }
    }
}
