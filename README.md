# VisorEffectManager

BepInEx 6 (IL2CPP) client plugin for SPT (Single Player Tarkov) that lets you manage the visual effects of face shield visors.

## Description

This plugin lets you individually remove the visual effects of visors in Escape from Tarkov: glass damage, scratches, blur, and distortion. Each effect can be toggled in the BepInEx configuration or with a keyboard shortcut.

## Requirements

- SPT 5.0.x (EFT `1.3.5.1` — Unity 6 / IL2CPP)
- BepInEx 6 / BepInXDX (included with SPT 5.0)

## Installation

1. Build the project or download the latest release (`v2.0.1`)
2. Copy `VisorEffectManager.dll` to `BepInEx/plugins/VisorEffectManager/` in your SPT folder
3. Start SPT

## Features

- **Individual control**: enable or disable the removal of each effect separately
- **Keyboard shortcuts**: toggle each effect in-game
- **Persistent settings**: all settings are saved and loaded automatically

Changes are applied immediately, including when the visor is swapped or toggled.

### Controllable Effects

| Effect       | Shader property   | Default hotkey   |
|--------------|-------------------|------------------|
| Glass damage | `_GlassDamageTex` | `Right Ctrl + 1` |
| Scratches    | `_ScratchesTex`   | `Right Ctrl + 2` |
| Blur         | `_BlurMask`       | `Right Ctrl + 3` |
| Distortion   | `_DistortMask`    | `Right Ctrl + 4` |

All effects are removed by default. Settings and hotkeys can be changed with the Configuration Manager (`F1` by default in SPT 5.0) or in `BepInEx/config/com.jero.visoreffectmanager.cfg`.

## Development

### Project Structure

```text
VisorEffectManager/
├── VisorEffectManager.cs  # BasePlugin entry point, config, and VisorHotkeyBehaviour (MonoBehaviour)
├── Patches/
│   └── FaceShieldPatch.cs # ModulePatch hooks on VisorEffect.SetMask and VisorEffect.OnRenderImageImpl
├── nuget.config           # SP-Tushonka NuGet feed configuration
└── VisorEffectManager.csproj
```

### Build

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0). Dependencies (`BepInEx.Unity.IL2CPP`, `EscapeFromTushonka.GameLibs`, `SPTushonka.Modules`) are restored automatically from the SP-Tushonka NuGet feed configured in `nuget.config` — no local game installation is required.

```powershell
dotnet build -c Release
```

The output is `bin/Release/VisorEffectManager.dll`.

### Technologies

- **BepInEx 6 (BepInXDX / IL2CPP)**: modding framework
- **HarmonyX**: code patching library
- **SPTushonka Reflection**: SPT patching utilities (`ModulePatch`) and IL2CPP analyzers

## License

MIT

## Author

silviohmartins
