# Hollow Knight DebugMod Legacy 1.2.2.1

[中文](#中文) | [English](#english)

面向 Hollow Knight `1.2.2.1` 的 DebugMod 维护版本，基于 [TheMulhima/HollowKnight.DebugMod](https://github.com/TheMulhima/HollowKnight.DebugMod) 及后续 Legacy UI 改进适配。

> 仅支持 Hollow Knight `1.2.2.1`、Unity `5.4.3f1`、Modding API `v37`。不要用于 1.4.3.2、1.5.78、Unity 6 或其他 API 版本。

## 中文

### 下载

- 当前正式包：[DebugMod-Legacy-1.2.2.1.zip](https://github.com/wzxnb2333/New.HK.Debug/releases/download/v1.4.10.5-r2/DebugMod-Legacy-1.2.2.1.zip)
- 校验文件：[SHA256SUMS.txt](https://github.com/wzxnb2333/New.HK.Debug/releases/download/v1.4.10.5-r2/SHA256SUMS.txt)

| 游戏版本 | 分支 | 固定下载 |
| --- | --- | --- |
| 1.5.12620 / Unity 6 | [`latest`](https://github.com/wzxnb2333/New.HK.Debug/tree/latest) | [DebugMod-Unity6-1.5.12620.zip](https://github.com/wzxnb2333/New.HK.Debug/releases/download/v1.4.10.5-r2/DebugMod-Unity6-1.5.12620.zip) |
| 1.5.78.11833 | [`legacy/1.5.78`](https://github.com/wzxnb2333/New.HK.Debug/tree/legacy/1.5.78) | [DebugMod-Legacy-1.5.78.zip](https://github.com/wzxnb2333/New.HK.Debug/releases/download/v1.4.10.5-r2/DebugMod-Legacy-1.5.78.zip) |
| 1.4.3.2 | [`legacy/1.4.3.2`](https://github.com/wzxnb2333/New.HK.Debug/tree/legacy/1.4.3.2) | [DebugMod-Legacy-1.4.3.2.zip](https://github.com/wzxnb2333/New.HK.Debug/releases/download/v1.4.10.5-r2/DebugMod-Legacy-1.4.3.2.zip) |
| **1.2.2.1** | [`legacy/1.2.2.1`](https://github.com/wzxnb2333/New.HK.Debug/tree/legacy/1.2.2.1) | [DebugMod-Legacy-1.2.2.1.zip](https://github.com/wzxnb2333/New.HK.Debug/releases/download/v1.4.10.5-r2/DebugMod-Legacy-1.2.2.1.zip) |

四个包不能混用。

### 兼容环境

- 游戏：Hollow Knight `1.2.2.1`（Windows 32 位）
- Unity：`5.4.3f1`
- Modding API：`1.2.2.1-37`（v37）
- 目标框架：`.NET Framework 3.5`
- 程序集版本：`1.4.10.5`
- 游戏内版本：`1.4.10.5-legacy-1.2.2.1-<hash>`
- Modding API：[1.2.2.1-37 Windows Release](https://github.com/wzxnb2333/api/releases/tag/1.2.2.1-37-windows)（[ModdingAPI-1.2.2.1-37-win-x64.zip](https://github.com/wzxnb2333/api/releases/download/1.2.2.1-37-windows/ModdingAPI-1.2.2.1-37-win-x64.zip)）

### 主要功能

- Silksong 风格 Canvas UI：玩法、物品、键位三个标签及顶部存档工具栏。
- English、简体中文、跟随游戏三种语言模式。
- 快速槽、文件槽、分页、覆盖确认、死亡恢复及跨场景存档状态。
- 文件槽“读取”复制到快速槽并立即加载；“存入”写入快速槽内容。
- F2 隐藏界面后，Hitbox 和敌人血条等覆盖层继续显示。
- 面板打开或启用“持续显示鼠标”时维持鼠标指针。
- 敌人扫描、自动扫描、血条、碰撞箱、克隆、删除、9999 HP。
- Boss 重置、三个竞技场、Bench Storage、Collision、Dreamgate Invulnerability。
- 控制台、完整/精简信息面板和可修改键位。
- 可在 v37 的 `选项 > MODS` 页面启用或禁用 DebugMod。

1.2.2.1 没有 Godmaster/Pantheon，本版本不包含相关入口或存档逻辑。

### 安装 Modding API v37

安装 API 会替换 `Assembly-CSharp.dll`。关闭游戏后先备份：

```text
<GAME_DIR>\hollow_knight_Data\Managed\Assembly-CSharp.dll
%USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight
```

下载官方 v37 Windows 包并解压到游戏根目录。确认以下目录存在：

```text
<GAME_DIR>\hollow_knight_Data\Managed\Mods
```

本机验证目录为 `D:\HK_ver\1221`。本机记录的程序集 SHA-256：

```text
原版 Assembly-CSharp.dll：B9884474B5662871C3AA1AF76D9C9E61FC3D930700738E45DB0ADF8FB3CBE728
v37  Assembly-CSharp.dll：4392CEC71DED1F6A06D2FC469D7D471BF46C343A57416E07B21D63FC103578B5
```

### 安装 DebugMod

v37 只扫描 `Managed\Mods` 根目录。不要放入 `Mods\DebugMod` 子目录。

```powershell
$game = 'D:\HK_ver\1221'
$mod = '<PATH_TO_DEBUGMOD_ZIP>'

Expand-Archive -LiteralPath $mod -DestinationPath "$game\hollow_knight_Data\Managed\Mods" -Force
```

最终 DLL 路径：

```text
D:\HK_ver\1221\hollow_knight_Data\Managed\Mods\DebugMod.dll
```

直接启动该版本的 EXE，不要通过 Steam 启动：

```powershell
Set-Location -LiteralPath 'D:\HK_ver\1221'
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

全部键位可在“键位”标签中修改、清除或直接执行。

### 构建与部署

`Source\LocalBuildProperties.props` 为忽略提交的本机配置。复制示例，并将路径指向已安装 v37 的 1.2.2.1 `Managed` 目录：

```powershell
Copy-Item -LiteralPath '.\Source\LocalBuildProperties_example.props' -Destination '.\Source\LocalBuildProperties.props'
dotnet restore '.\DebugMod.sln'
dotnet build '.\DebugMod.sln' -c Release -t:Rebuild
pwsh -NoProfile -File '.\scripts\validate-legacy-1221.ps1' -RequireArtifacts
git diff --check
```

Release 构建会将 DLL、PDB、XML 复制到 `OutputDirectory` 根目录，并生成：

```text
Source\DebugMod-Legacy-1.2.2.1.zip
Source\SHA.txt
Source\VERSION.txt
```

ZIP 只包含 `DebugMod.dll`、`DebugMod.pdb`、`DebugMod.xml`、`README.md`。

### 日志、设置和存档状态

```text
Mod 日志：%USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight\ModLog.txt
Unity 日志：%USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight\output_log.txt
设置：%USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight\DebugModData\Settings 1.2.2.1.json
存档状态：%USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight\DebugModData\Savestates 1.2.2.1
```

设置和存档状态均与其他游戏版本隔离。首次验证请使用空白存档状态页，并提前备份整个 LocalLow 目录。

### 卸载与恢复

关闭游戏后删除：

```text
<GAME_DIR>\hollow_knight_Data\Managed\Mods\DebugMod.dll
<GAME_DIR>\hollow_knight_Data\Managed\Mods\DebugMod.pdb
<GAME_DIR>\hollow_knight_Data\Managed\Mods\DebugMod.xml
```

停用 Modding API 时，恢复原版 `Assembly-CSharp.dll`。恢复 LocalLow 备份会覆盖备份后产生的游戏进度，默认不要自动恢复。

## English

### Download

- Current package: [DebugMod-Legacy-1.2.2.1.zip](https://github.com/wzxnb2333/New.HK.Debug/releases/download/v1.4.10.5-r2/DebugMod-Legacy-1.2.2.1.zip)
- Checksums: [SHA256SUMS.txt](https://github.com/wzxnb2333/New.HK.Debug/releases/download/v1.4.10.5-r2/SHA256SUMS.txt)

| Game version | Branch | Fixed download |
| --- | --- | --- |
| 1.5.12620 / Unity 6 | [`latest`](https://github.com/wzxnb2333/New.HK.Debug/tree/latest) | [DebugMod-Unity6-1.5.12620.zip](https://github.com/wzxnb2333/New.HK.Debug/releases/download/v1.4.10.5-r2/DebugMod-Unity6-1.5.12620.zip) |
| 1.5.78.11833 | [`legacy/1.5.78`](https://github.com/wzxnb2333/New.HK.Debug/tree/legacy/1.5.78) | [DebugMod-Legacy-1.5.78.zip](https://github.com/wzxnb2333/New.HK.Debug/releases/download/v1.4.10.5-r2/DebugMod-Legacy-1.5.78.zip) |
| 1.4.3.2 | [`legacy/1.4.3.2`](https://github.com/wzxnb2333/New.HK.Debug/tree/legacy/1.4.3.2) | [DebugMod-Legacy-1.4.3.2.zip](https://github.com/wzxnb2333/New.HK.Debug/releases/download/v1.4.10.5-r2/DebugMod-Legacy-1.4.3.2.zip) |
| **1.2.2.1** | [`legacy/1.2.2.1`](https://github.com/wzxnb2333/New.HK.Debug/tree/legacy/1.2.2.1) | [DebugMod-Legacy-1.2.2.1.zip](https://github.com/wzxnb2333/New.HK.Debug/releases/download/v1.4.10.5-r2/DebugMod-Legacy-1.2.2.1.zip) |

Packages are not interchangeable.

### Compatibility

- Game: Hollow Knight `1.2.2.1` for Windows x86
- Unity: `5.4.3f1`
- Modding API: `1.2.2.1-37` (v37)
- Target framework: `.NET Framework 3.5`
- Assembly version: `1.4.10.5`
- In-game version: `1.4.10.5-legacy-1.2.2.1-<hash>`
- Modding API: [1.2.2.1-37 Windows release](https://github.com/wzxnb2333/api/releases/tag/1.2.2.1-37-windows) ([ModdingAPI-1.2.2.1-37-win-x64.zip](https://github.com/wzxnb2333/api/releases/download/1.2.2.1-37-windows/ModdingAPI-1.2.2.1-37-win-x64.zip))

This build supports only Hollow Knight 1.2.2.1 with Modding API v37. It is not compatible with the 1.4.3.2, 1.5.78, or Unity 6 builds.

### Features

- Silksong-style Canvas UI with Gameplay, Items, and Keybinds tabs plus a top save-state toolbar.
- English, Simplified Chinese, and Follow Game language modes.
- Quickslot and file save states, pages, overwrite confirmation, death recovery, and cross-scene restore.
- Reading a file slot copies it to the quickslot and loads immediately; writing stores the quickslot.
- Hitboxes and enemy overlays remain active while F2 hides the interface.
- Stable cursor while panels are open or the always-visible cursor option is enabled.
- Enemy scan, auto scan, HP bars, collision display, clone, delete, and 9999 HP.
- Boss reset, all three Colosseum trials, Bench Storage, Collision, and Dreamgate Invulnerability.
- Console, full/minimal information panels, and editable keybinds.
- Enable or disable DebugMod from the v37 `Options > MODS` page.

Hollow Knight 1.2.2.1 has no Godmaster/Pantheon content, so this build contains no Pantheon UI or save-state logic.

### Install and launch

Close the game and back up the original `Assembly-CSharp.dll` plus the complete LocalLow directory. Install the official v37 Windows package into the game root. Extract the DebugMod ZIP directly into `hollow_knight_Data\Managed\Mods`; v37 does not scan DebugMod subdirectories.

Launch the exact executable directly, never through Steam:

```powershell
Set-Location -LiteralPath 'D:\HK_ver\1221'
& '.\hollow_knight.exe'
```

### Build and deploy

`Source\LocalBuildProperties.props` is machine-local and ignored by Git. Copy `LocalBuildProperties_example.props`, point it to the v37-patched 1.2.2.1 Managed directory, then run the restore, rebuild, validation, and `git diff --check` commands from the Chinese section.

Release builds deploy `DebugMod.dll`, `DebugMod.pdb`, and `DebugMod.xml` directly to `OutputDirectory`. They also create `Source\DebugMod-Legacy-1.2.2.1.zip`, `Source\SHA.txt`, and `Source\VERSION.txt`.

### Logs, settings, and save states

```text
Mod log: %USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight\ModLog.txt
Unity log: %USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight\output_log.txt
Settings: %USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight\DebugModData\Settings 1.2.2.1.json
Save states: %USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight\DebugModData\Savestates 1.2.2.1
```

Both paths are isolated from all other supported game versions.

### Uninstall and restore

Close the game and remove `DebugMod.dll`, `DebugMod.pdb`, and `DebugMod.xml` from `Managed\Mods`. Restore the original `Assembly-CSharp.dll` to disable Modding API. Restoring a LocalLow backup overwrites progress created after that backup.

### Credits

Based on [TheMulhima/HollowKnight.DebugMod](https://github.com/TheMulhima/HollowKnight.DebugMod). All supported builds are maintained at [wzxnb2333/New.HK.Debug](https://github.com/wzxnb2333/New.HK.Debug).
