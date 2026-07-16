# HK New DebugMod Legacy

[中文](#中文) | [English](#english)

Hollow Knight 旧版 DebugMod，基于 [TheMulhima/HollowKnight.DebugMod](https://github.com/TheMulhima/HollowKnight.DebugMod) 继续维护。四个受支持版本统一发布在 [wzxnb2333/New.HK.Debug](https://github.com/wzxnb2333/New.HK.Debug)。

> 目前只保证 Hollow Knight `1.5.78.11833` 可用。更早版本尚未验证，不属于当前支持范围。

## 中文

### 下载

- 当前正式包：[DebugMod-Legacy-1.5.78.zip](https://github.com/wzxnb2333/New.HK.Debug/releases/download/v1.4.10.5-r2/DebugMod-Legacy-1.5.78.zip)
- 校验文件：[SHA256SUMS.txt](https://github.com/wzxnb2333/New.HK.Debug/releases/download/v1.4.10.5-r2/SHA256SUMS.txt)
- Modding API v77：[官方 Release](https://github.com/hk-modding/api/releases/tag/1.5.78.11833-77)

正式 Release 标签为 `v1.4.10.5-r2`。原独立仓库的 `v1.0.0` 标签保留。为保持旧 DebugMod 兼容性，程序集版本继续使用 `1.4.10.5`，游戏内版本带有 `legacy-1.5.78` 标识。

| 游戏版本 | 分支 | 固定下载 |
| --- | --- | --- |
| 1.5.12620 / Unity 6 | [`latest`](https://github.com/wzxnb2333/New.HK.Debug/tree/latest) | [DebugMod-Unity6-1.5.12620.zip](https://github.com/wzxnb2333/New.HK.Debug/releases/download/v1.4.10.5-r2/DebugMod-Unity6-1.5.12620.zip) |
| **1.5.78.11833** | [`legacy/1.5.78`](https://github.com/wzxnb2333/New.HK.Debug/tree/legacy/1.5.78) | [DebugMod-Legacy-1.5.78.zip](https://github.com/wzxnb2333/New.HK.Debug/releases/download/v1.4.10.5-r2/DebugMod-Legacy-1.5.78.zip) |
| 1.4.3.2 | [`legacy/1.4.3.2`](https://github.com/wzxnb2333/New.HK.Debug/tree/legacy/1.4.3.2) | [DebugMod-Legacy-1.4.3.2.zip](https://github.com/wzxnb2333/New.HK.Debug/releases/download/v1.4.10.5-r2/DebugMod-Legacy-1.4.3.2.zip) |
| 1.2.2.1 | [`legacy/1.2.2.1`](https://github.com/wzxnb2333/New.HK.Debug/tree/legacy/1.2.2.1) | [DebugMod-Legacy-1.2.2.1.zip](https://github.com/wzxnb2333/New.HK.Debug/releases/download/v1.4.10.5-r2/DebugMod-Legacy-1.2.2.1.zip) |

四个包不能混用。

### 兼容环境

- 游戏：Hollow Knight `1.5.78.11833`
- Unity：`2020.2.2f1`
- Modding API：`v77`
- 目标框架：`.NET Framework 4.7.2`
- Windows API 包 SHA-256：`bc9f0db3d0916b05cd5a2420bb602fb1b239ce3ff6c289fd84bffb682fb8f1d6`

此版本不能用于 Unity 6 游戏版本。更早游戏版本可能需要不同的 Modding API 和单独适配。

### 主要功能

- Silksong 风格 Canvas UI：玩法、物品、键位三个标签及顶部存档工具栏。
- English、简体中文、跟随游戏三种界面语言。
- 快速槽、文件槽、分页、覆盖确认、死亡恢复和跨场景存档状态。
- 文件槽“读取”会复制到快速槽并立即加载；“存入”写入快速槽内容。
- F2 隐藏界面后，Hitbox 和敌人覆盖层继续显示。
- 调试界面打开时鼠标指针稳定显示，也可启用游戏内持续指针。
- 敌人扫描、血条、碰撞箱、克隆、删除、9999 HP、控制台和信息面板。
- 保留旧 Modding API 生命周期、神居预加载、ModInterop 和公开扩展接口。

### 安装与启动

安装前先备份游戏目录中将被覆盖的文件，以及：

```text
%USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight
```

1. 关闭游戏。
2. 下载官方 `moddingapi.v77.windows.zip`，将其中内容解压到 `<LEGACY_GAME_DIR>\hollow_knight_Data\Managed` 并覆盖同名文件。
3. 创建 `<LEGACY_GAME_DIR>\hollow_knight_Data\Managed\Mods\DebugMod`。
4. 将 `DebugMod-Legacy-1.5.78.zip` 中的 DLL、PDB、XML 和 README 解压到该目录。
5. 从旧版游戏目录直接启动 `hollow_knight.exe`。不要使用 Steam 库启动，否则可能打开当前正式版游戏。

```powershell
$game = '<LEGACY_GAME_DIR>'
$api = '<PATH_TO_MODDING_API_V77_ZIP>'
$mod = '<PATH_TO_DEBUGMOD_LEGACY_ZIP>'

Expand-Archive -LiteralPath $api -DestinationPath "$game\hollow_knight_Data\Managed" -Force
New-Item -ItemType Directory -Path "$game\hollow_knight_Data\Managed\Mods\DebugMod" -Force
Expand-Archive -LiteralPath $mod -DestinationPath "$game\hollow_knight_Data\Managed\Mods\DebugMod" -Force

Set-Location -LiteralPath $game
& '.\hollow_knight.exe'
```

### 默认快捷键

| 按键 | 功能 |
| --- | --- |
| F1 | 显示/隐藏信息面板 |
| F2 | 显示/隐藏全部 DebugMod 界面 |
| F3 | 显示/隐藏主面板 |
| F4 | 显示/隐藏控制台 |
| F6 | 轮换信息面板 |
| F9 | 显示/隐藏敌人面板 |

全部键位均可在“键位”标签中修改、清除或直接执行。

### 构建与部署

`Source\LocalBuildProperties.props` 是本机配置，不提交到仓库。首次构建时复制示例文件，并将引用目录和输出目录改为本机旧版游戏路径：

```powershell
Copy-Item -LiteralPath '.\Source\LocalBuildProperties_example.props' -Destination '.\Source\LocalBuildProperties.props'
pwsh -NoProfile -File '.\scripts\validate-legacy-migration.ps1'
dotnet restore '.\DebugMod.sln'
dotnet build '.\DebugMod.sln' -c Release -t:Rebuild
pwsh -NoProfile -File '.\scripts\validate-legacy-migration.ps1' -RequireArtifacts
```

Release 构建会部署 DLL、PDB、XML，并生成：

```text
Source\DebugMod-Legacy-1.5.78.zip
Source\SHA.txt
Source\VERSION.txt
```

### 日志、配置与存档状态

```text
Mod 日志：%USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight\ModLog.txt
Unity 日志：%USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight\Player.log
全局配置：%USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight\DebugMod.GlobalSettings.json
存档状态：%USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight\DebugModData\Savestates Current Patch
备份目录：<BACKUP_DIR>
```

不同 DebugMod 版本继续共用 `Savestates Current Patch`。字段可能不兼容；不要自动迁移、批量改写或删除重要状态。首次验证请使用空白页，并提前备份整个 LocalLow 目录。

### 卸载与恢复

关闭游戏后，删除：

```text
<LEGACY_GAME_DIR>\hollow_knight_Data\Managed\Mods\DebugMod
```

若要停用 Modding API，恢复安装前备份的 `Assembly-CSharp.dll` 和 `mscorlib.dll`。需要完全干净的游戏目录时，重新下载对应 depot。恢复 LocalLow 备份会覆盖备份之后产生的游戏进度。

## English

### Download

- Current package: [DebugMod-Legacy-1.5.78.zip](https://github.com/wzxnb2333/New.HK.Debug/releases/download/v1.4.10.5-r2/DebugMod-Legacy-1.5.78.zip)
- Checksums: [SHA256SUMS.txt](https://github.com/wzxnb2333/New.HK.Debug/releases/download/v1.4.10.5-r2/SHA256SUMS.txt)
- Modding API v77: [official release](https://github.com/hk-modding/api/releases/tag/1.5.78.11833-77)

The consolidated release tag is `v1.4.10.5-r2`; the standalone repository's `v1.0.0` tag remains available. The assembly version stays at `1.4.10.5` for compatibility with the original DebugMod, and the in-game version contains the `legacy-1.5.78` suffix.

| Game version | Branch | Fixed download |
| --- | --- | --- |
| 1.5.12620 / Unity 6 | [`latest`](https://github.com/wzxnb2333/New.HK.Debug/tree/latest) | [DebugMod-Unity6-1.5.12620.zip](https://github.com/wzxnb2333/New.HK.Debug/releases/download/v1.4.10.5-r2/DebugMod-Unity6-1.5.12620.zip) |
| **1.5.78.11833** | [`legacy/1.5.78`](https://github.com/wzxnb2333/New.HK.Debug/tree/legacy/1.5.78) | [DebugMod-Legacy-1.5.78.zip](https://github.com/wzxnb2333/New.HK.Debug/releases/download/v1.4.10.5-r2/DebugMod-Legacy-1.5.78.zip) |
| 1.4.3.2 | [`legacy/1.4.3.2`](https://github.com/wzxnb2333/New.HK.Debug/tree/legacy/1.4.3.2) | [DebugMod-Legacy-1.4.3.2.zip](https://github.com/wzxnb2333/New.HK.Debug/releases/download/v1.4.10.5-r2/DebugMod-Legacy-1.4.3.2.zip) |
| 1.2.2.1 | [`legacy/1.2.2.1`](https://github.com/wzxnb2333/New.HK.Debug/tree/legacy/1.2.2.1) | [DebugMod-Legacy-1.2.2.1.zip](https://github.com/wzxnb2333/New.HK.Debug/releases/download/v1.4.10.5-r2/DebugMod-Legacy-1.2.2.1.zip) |

Packages are not interchangeable.

### Compatibility

- Game: Hollow Knight `1.5.78.11833`
- Unity: `2020.2.2f1`
- Modding API: `v77`
- Target framework: `.NET Framework 4.7.2`
- Windows API package SHA-256: `bc9f0db3d0916b05cd5a2420bb602fb1b239ce3ff6c289fd84bffb682fb8f1d6`

This build is not compatible with the Unity 6 game release. Earlier game builds may require a different Modding API and separate compatibility work.

### Features

- Silksong-style Canvas UI with Gameplay, Items, and Keybinds tabs plus a top save-state toolbar.
- English, Simplified Chinese, and Follow Game language modes.
- Quickslot and file save states, pages, overwrite confirmation, death recovery, and cross-scene restore.
- Reading a file slot copies it to the quickslot and loads it immediately; writing stores the current quickslot.
- Hitboxes and enemy overlays remain active when F2 hides the interface.
- Stable cursor while DebugMod panels are open, with an optional always-visible in-game cursor.
- Enemy scan, HP bars, collision display, clone, delete, 9999 HP, console, and information panels.
- Original Modding API lifecycle, Pantheon preloads, ModInterop, and public extension interfaces remain available.

### Install and launch

Back up the game files that Modding API replaces and the following data directory before installation:

```text
%USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight
```

1. Close the game.
2. Download `moddingapi.v77.windows.zip` from the official release and extract it into `<LEGACY_GAME_DIR>\hollow_knight_Data\Managed`, replacing matching files.
3. Create `<LEGACY_GAME_DIR>\hollow_knight_Data\Managed\Mods\DebugMod`.
4. Extract the DLL, PDB, XML, and README from `DebugMod-Legacy-1.5.78.zip` into that directory.
5. Start `hollow_knight.exe` directly from the legacy game directory. Starting it from the Steam library may open the current retail build instead.

Use the PowerShell commands from the Chinese section, replacing the placeholder paths.

### Default shortcuts

| Key | Action |
| --- | --- |
| F1 | Toggle information panel |
| F2 | Toggle all DebugMod panels |
| F3 | Toggle main panel |
| F4 | Toggle console |
| F6 | Cycle information panels |
| F9 | Toggle enemy panel |

All bindings can be changed, cleared, or executed from the Keybinds tab.

### Build and deploy

`Source\LocalBuildProperties.props` is machine-local and must stay untracked. Copy the example and set the reference and output directories to the local legacy game installation, then run the build commands from the Chinese section.

Release builds deploy the DLL, PDB, and XML and create:

```text
Source\DebugMod-Legacy-1.5.78.zip
Source\SHA.txt
Source\VERSION.txt
```

### Logs, settings, and save states

```text
Mod log: %USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight\ModLog.txt
Unity log: %USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight\Player.log
Global settings: %USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight\DebugMod.GlobalSettings.json
Save states: %USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight\DebugModData\Savestates Current Patch
Backup: <BACKUP_DIR>
```

DebugMod builds share `Savestates Current Patch`. Fields may differ between versions. Do not automatically migrate, rewrite, or delete important states. Use an empty page for initial testing and back up the complete LocalLow directory first.

### Uninstall and restore

Close the game and remove `<LEGACY_GAME_DIR>\hollow_knight_Data\Managed\Mods\DebugMod`. To disable Modding API, restore the original `Assembly-CSharp.dll` and `mscorlib.dll`. Re-download the matching depot for a fully clean game directory. Restoring a LocalLow backup overwrites progress created after that backup.

### Project relationship and credits

This branch keeps the original commit history from [TheMulhima/HollowKnight.DebugMod](https://github.com/TheMulhima/HollowKnight.DebugMod). All supported builds are maintained at [wzxnb2333/New.HK.Debug](https://github.com/wzxnb2333/New.HK.Debug).

Original DebugMod contributors include Seanpr, 56, The Embraced One, KDT, Mulhima, Cerpin, DemoJameson, Magnetic Pizza, jhearom, pseudorandomhk, Flib, flukebull, SFGrenade, and other project contributors.
