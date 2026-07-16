# Hollow Knight DebugMod - Unity 6 Fork

[English](#english) | 简体中文

这是 [TheMulhima/HollowKnight.DebugMod](https://github.com/TheMulhima/HollowKnight.DebugMod)
的社区 Fork，适配 Windows Steam 版 Hollow Knight `1.5.12620`、Unity
`6000.0.61f1` 和 BepInEx `5.4.23.4`。

当前正式包：[DebugMod-Unity6-1.5.12620.zip](https://github.com/wzxnb2333/New.HK.Debug/releases/download/v1.4.10.5-r2/DebugMod-Unity6-1.5.12620.zip)

## 版本与下载

| 游戏版本 | 分支 | 固定下载 |
| --- | --- | --- |
| **1.5.12620 / Unity 6** | [`latest`](https://github.com/wzxnb2333/New.HK.Debug/tree/latest) | [DebugMod-Unity6-1.5.12620.zip](https://github.com/wzxnb2333/New.HK.Debug/releases/download/v1.4.10.5-r2/DebugMod-Unity6-1.5.12620.zip) |
| 1.5.78.11833 | [`legacy/1.5.78`](https://github.com/wzxnb2333/New.HK.Debug/tree/legacy/1.5.78) | [DebugMod-Legacy-1.5.78.zip](https://github.com/wzxnb2333/New.HK.Debug/releases/download/v1.4.10.5-r2/DebugMod-Legacy-1.5.78.zip) |
| 1.4.3.2 | [`legacy/1.4.3.2`](https://github.com/wzxnb2333/New.HK.Debug/tree/legacy/1.4.3.2) | [DebugMod-Legacy-1.4.3.2.zip](https://github.com/wzxnb2333/New.HK.Debug/releases/download/v1.4.10.5-r2/DebugMod-Legacy-1.4.3.2.zip) |
| 1.2.2.1 | [`legacy/1.2.2.1`](https://github.com/wzxnb2333/New.HK.Debug/tree/legacy/1.2.2.1) | [DebugMod-Legacy-1.2.2.1.zip](https://github.com/wzxnb2333/New.HK.Debug/releases/download/v1.4.10.5-r2/DebugMod-Legacy-1.2.2.1.zip) |

四个包必须匹配对应游戏版本，不能混用。发布校验值见同一 Release 内的 [`SHA256SUMS.txt`](https://github.com/wzxnb2333/New.HK.Debug/releases/download/v1.4.10.5-r2/SHA256SUMS.txt)。

## 主要变化

- 从旧 Modding API 迁移为 BepInEx 5 + HarmonyX 插件，不修改游戏原始程序集。
- 使用 Silksong DebugMod 风格的 Canvas UI：玩法、物品、键位三个主标签，以及顶部存档面板。
- 支持 English、简体中文和跟随游戏语言，运行时切换后立即生效。
- 支持隐藏 DebugMod 界面后持续显示碰撞箱。
- 支持未暂停时持续显示鼠标指针并保留鼠标输入。
- 文件存档槽提供“读取 / 存入”：读取会复制到快速槽并立即加载，存入会写入快速槽内容。
- 保留 DebugMod 内置作弊、物品、敌人、Boss、信息面板、控制台、键位和分页存档功能。

本 Fork 不提供旧 `Modding.Mod`、`ICustomMenuMod`、`IGlobalSettings`、第三方
`DebugAddition` 或通用旧 Modding API 兼容层。

## 功能

- 无敌、无限生命/灵魂、穿墙、时间缩放与逐帧推进
- 技能、法术、护符、物品、货币和升级管理
- 敌人扫描、血条、碰撞箱、克隆、删除和击杀
- Boss 重置、梦之门、出生点与跨场景传送
- 快速槽、文件槽、分页、覆盖确认和死亡自动读取
- 信息面板、控制台、自定义键位和界面语言设置

## 安装

1. 下载并安装 [BepInEx 5.4.23.4 x64](https://github.com/BepInEx/BepInEx/releases/tag/v5.4.23.4)
   到 Hollow Knight 游戏根目录。
2. 启动并退出游戏一次，确认生成 `BepInEx/LogOutput.log`。
3. 下载正式包 [DebugMod-Unity6-1.5.12620.zip](https://github.com/wzxnb2333/New.HK.Debug/releases/download/v1.4.10.5-r2/DebugMod-Unity6-1.5.12620.zip)。
4. 将 `DebugMod.dll` 放入：

   ```text
   Hollow Knight/BepInEx/plugins/DebugMod/DebugMod.dll
   ```

5. 启动游戏，默认按 `F2` 显示或隐藏 DebugMod 界面。

不要覆盖 `hollow_knight_Data/Managed/Assembly-CSharp.dll`。从旧版 DebugMod
升级前，建议先移除旧插件并备份 LocalLow 目录。

## 界面与键位

主面板包含“玩法 / 物品 / 键位”三个标签。存档面板位于屏幕顶部，可独立展开和折叠。
玩法页的常用开关使用两列排布；敌人、控制台和信息面板保持独立显示。

默认界面语言为 English，可在“玩法 > 界面面板 > 界面语言”切换为简体中文或跟随游戏。
跟随游戏时，任意 `ZH*` 游戏语言代码使用简体中文，其他语言使用英文。

```text
F1  切换信息面板
F2  显示/隐藏全部界面
F3  切换主面板
F4  切换控制台
F6  切换完整/精简信息面板
F9  切换敌人面板
`   打开键位标签
```

## 配置、存档与日志

```text
%USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight\DebugModData\Settings.json
%USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight\DebugModData\Savestates Current Patch
Hollow Knight\BepInEx\LogOutput.log
%USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight\Player.log
```

设置文件损坏时会回退到默认设置。删除 `Settings.json` 可完全重置 DebugMod 配置。

## 本地构建

需要 .NET 9 SDK、已安装的 Hollow Knight `1.5.12620` 和对应游戏程序集。
将 `Source/LocalBuildProperties_example.props` 复制为
`Source/LocalBuildProperties.props`，然后设置 `HollowKnightGameFolder`。

```powershell
dotnet restore DebugMod.sln
dotnet build DebugMod.sln -c Release
```

构建产物位于 `Source/bin/Release/DebugMod.dll`。Release 构建还会生成
`Source/DebugMod.zip`，并复制插件到 `LocalBuildProperties.props` 配置的输出目录。

## 卸载与回滚

删除 `BepInEx/plugins/DebugMod` 即可卸载 DebugMod。若要完整移除 BepInEx，删除游戏目录中的
`BepInEx`、`winhttp.dll`、`doorstop_config.ini` 和 `.doorstop_version`。

DebugMod 不修改 Steam 原始程序集。存档状态目录可独立保留或删除。操作前建议备份：

```text
%USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight
```

## 致谢

原版 DebugMod 及其贡献者：Seanpr、56、The Embraced One、KDT、Mulhima、Cerpin、
DemoJameson、Magnetic Pizza、jhearom、pseudorandomhk、Flib、flukebull、SFGrenade。

Silksong DebugMod 为本次 Unity 6 迁移和界面实现提供了同源参考。

---

## English

This is a community fork of
[TheMulhima/HollowKnight.DebugMod](https://github.com/TheMulhima/HollowKnight.DebugMod),
updated for the Windows Steam build of Hollow Knight `1.5.12620`, Unity
`6000.0.61f1`, and BepInEx `5.4.23.4`.

Current release: [DebugMod-Unity6-1.5.12620.zip](https://github.com/wzxnb2333/New.HK.Debug/releases/download/v1.4.10.5-r2/DebugMod-Unity6-1.5.12620.zip)

## Supported builds

| Game version | Branch | Fixed download |
| --- | --- | --- |
| **1.5.12620 / Unity 6** | [`latest`](https://github.com/wzxnb2333/New.HK.Debug/tree/latest) | [DebugMod-Unity6-1.5.12620.zip](https://github.com/wzxnb2333/New.HK.Debug/releases/download/v1.4.10.5-r2/DebugMod-Unity6-1.5.12620.zip) |
| 1.5.78.11833 | [`legacy/1.5.78`](https://github.com/wzxnb2333/New.HK.Debug/tree/legacy/1.5.78) | [DebugMod-Legacy-1.5.78.zip](https://github.com/wzxnb2333/New.HK.Debug/releases/download/v1.4.10.5-r2/DebugMod-Legacy-1.5.78.zip) |
| 1.4.3.2 | [`legacy/1.4.3.2`](https://github.com/wzxnb2333/New.HK.Debug/tree/legacy/1.4.3.2) | [DebugMod-Legacy-1.4.3.2.zip](https://github.com/wzxnb2333/New.HK.Debug/releases/download/v1.4.10.5-r2/DebugMod-Legacy-1.4.3.2.zip) |
| 1.2.2.1 | [`legacy/1.2.2.1`](https://github.com/wzxnb2333/New.HK.Debug/tree/legacy/1.2.2.1) | [DebugMod-Legacy-1.2.2.1.zip](https://github.com/wzxnb2333/New.HK.Debug/releases/download/v1.4.10.5-r2/DebugMod-Legacy-1.2.2.1.zip) |

Packages are not interchangeable. Verify downloads against [`SHA256SUMS.txt`](https://github.com/wzxnb2333/New.HK.Debug/releases/download/v1.4.10.5-r2/SHA256SUMS.txt) from the same release.

## Highlights

- Migrated from the legacy Modding API to a BepInEx 5 and HarmonyX plugin without patching game assemblies.
- Silksong DebugMod-style Canvas UI with Gameplay, Items, and Keybinds tabs plus a top savestate panel.
- English, Simplified Chinese, and Follow Game language modes with immediate runtime switching.
- Hitboxes remain visible while the DebugMod interface is hidden.
- Optional persistent mouse cursor and mouse input while the game is unpaused.
- File slots expose Read and Write actions. Read copies the file state to the quickslot and immediately loads it; Write stores the current quickslot.
- Built-in cheats, inventory tools, enemy tools, boss controls, information panels, console, keybinds, and paged savestates remain available.

This fork does not provide the legacy `Modding.Mod`, `ICustomMenuMod`,
`IGlobalSettings`, third-party `DebugAddition`, or a general legacy Modding API
compatibility layer.

## Installation

1. Install [BepInEx 5.4.23.4 x64](https://github.com/BepInEx/BepInEx/releases/tag/v5.4.23.4)
   into the Hollow Knight game directory.
2. Start and close the game once, then confirm that `BepInEx/LogOutput.log` exists.
3. Download [DebugMod-Unity6-1.5.12620.zip](https://github.com/wzxnb2333/New.HK.Debug/releases/download/v1.4.10.5-r2/DebugMod-Unity6-1.5.12620.zip).
4. Place `DebugMod.dll` at:

   ```text
   Hollow Knight/BepInEx/plugins/DebugMod/DebugMod.dll
   ```

5. Start the game. Press `F2` to show or hide the DebugMod interface.

Do not overwrite `hollow_knight_Data/Managed/Assembly-CSharp.dll`. Remove older
DebugMod installations and back up the LocalLow directory before upgrading.

## Default keybinds

```text
F1  Toggle information panel
F2  Toggle all DebugMod UI
F3  Toggle main panel
F4  Toggle console
F6  Switch full/minimal information panel
F9  Toggle enemy panel
`   Open the Keybinds tab
```

## Configuration, savestates, and logs

```text
%USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight\DebugModData\Settings.json
%USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight\DebugModData\Savestates Current Patch
Hollow Knight\BepInEx\LogOutput.log
%USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight\Player.log
```

Invalid settings fall back to defaults. Delete `Settings.json` to reset all
DebugMod settings.

## Building locally

Install the .NET 9 SDK and Hollow Knight `1.5.12620`. Copy
`Source/LocalBuildProperties_example.props` to
`Source/LocalBuildProperties.props`, then set `HollowKnightGameFolder`.

```powershell
dotnet restore DebugMod.sln
dotnet build DebugMod.sln -c Release
```

The DLL is written to `Source/bin/Release/DebugMod.dll`. Release builds also
create `Source/DebugMod.zip` and copy the plugin to the configured output
directory.

## Uninstalling

Delete `BepInEx/plugins/DebugMod` to remove DebugMod. To remove BepInEx as
well, delete `BepInEx`, `winhttp.dll`, `doorstop_config.ini`, and
`.doorstop_version` from the game directory.

DebugMod does not modify the original Steam assemblies. Back up this directory
before changing or deleting savestates:

```text
%USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight
```

## Credits

Original DebugMod and contributors: Seanpr, 56, The Embraced One, KDT,
Mulhima, Cerpin, DemoJameson, Magnetic Pizza, jhearom, pseudorandomhk, Flib,
flukebull, and SFGrenade.

Silksong DebugMod served as a related reference for the Unity 6 migration and
interface implementation.
