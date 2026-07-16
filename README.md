# Hollow Knight DebugMod Legacy 1.4.3.2

[中文](#中文) | [English](#english)

面向 Hollow Knight `1.4.3.2` 的 DebugMod 本地适配，基于 [TheMulhima/HollowKnight.DebugMod](https://github.com/TheMulhima/HollowKnight.DebugMod) 和现有 1.5.78 Legacy 版本继续维护。

> 仅支持 Hollow Knight `1.4.3.2`、Unity `2017.4.10f1`、Modding API `v60`。不要用于 1.5.78、Unity 6 或其他 Modding API 版本。

## 中文

### 下载

- 当前正式包：[DebugMod-Legacy-1.4.3.2.zip](https://github.com/wzxnb2333/New.HK.Debug/releases/download/v1.4.10.5-r2/DebugMod-Legacy-1.4.3.2.zip)
- 校验文件：[SHA256SUMS.txt](https://github.com/wzxnb2333/New.HK.Debug/releases/download/v1.4.10.5-r2/SHA256SUMS.txt)

| 游戏版本 | 分支 | 固定下载 |
| --- | --- | --- |
| 1.5.12620 / Unity 6 | [`latest`](https://github.com/wzxnb2333/New.HK.Debug/tree/latest) | [DebugMod-Unity6-1.5.12620.zip](https://github.com/wzxnb2333/New.HK.Debug/releases/download/v1.4.10.5-r2/DebugMod-Unity6-1.5.12620.zip) |
| 1.5.78.11833 | [`legacy/1.5.78`](https://github.com/wzxnb2333/New.HK.Debug/tree/legacy/1.5.78) | [DebugMod-Legacy-1.5.78.zip](https://github.com/wzxnb2333/New.HK.Debug/releases/download/v1.4.10.5-r2/DebugMod-Legacy-1.5.78.zip) |
| **1.4.3.2** | [`legacy/1.4.3.2`](https://github.com/wzxnb2333/New.HK.Debug/tree/legacy/1.4.3.2) | [DebugMod-Legacy-1.4.3.2.zip](https://github.com/wzxnb2333/New.HK.Debug/releases/download/v1.4.10.5-r2/DebugMod-Legacy-1.4.3.2.zip) |
| 1.2.2.1 | [`legacy/1.2.2.1`](https://github.com/wzxnb2333/New.HK.Debug/tree/legacy/1.2.2.1) | [DebugMod-Legacy-1.2.2.1.zip](https://github.com/wzxnb2333/New.HK.Debug/releases/download/v1.4.10.5-r2/DebugMod-Legacy-1.2.2.1.zip) |

四个包不能混用。

### 兼容环境

- 游戏：Hollow Knight `1.4.3.2`
- Unity：`2017.4.10f1`
- Modding API：`1.4.3.2-60`（v60）
- 目标框架：`.NET Framework 3.5`
- 程序集版本：`1.4.10.5`
- 游戏内版本：`1.4.10.5-legacy-1.4.3.2-<hash>`
- Windows API 包：[官方 Release](https://github.com/hk-modding/api/releases/tag/1.4.3.2-60)
- API ZIP SHA-256：`A84571DE7DD8E0EA2F2528E132359F6F37A3CD161472C104E19D0C9FEA874E51`

### 主要功能

- Silksong 风格 Canvas UI：玩法、物品、键位三个标签和顶部存档工具栏。
- English、简体中文、跟随游戏三种语言模式。
- 快速槽、文件槽、分页、覆盖确认、死亡恢复和跨场景存档状态。
- 文件槽“读取”复制到快速槽并立即加载；“存入”写入快速槽内容。
- F2 隐藏界面后，Hitbox、敌人血条等覆盖层继续显示。
- 面板打开及“持续显示鼠标”模式下稳定维持鼠标指针。
- 敌人扫描、血条、碰撞箱、克隆、删除、9999 HP、控制台和信息面板。
- 竞技场、神居预加载、Boss、Bench Storage、Collision 和 Dreamgate Invulnerability。
- 保留 ModInterop、第三方键位、自定义信息面板、`TextButton` 和 `ImageButton` 扩展。
- 可在 v60 的 `选项 > MODS` 页面启用或禁用 DebugMod。

### 安装 Modding API v60

安装会替换 `Assembly-CSharp.dll`。先关闭游戏并备份：

```text
<GAME_DIR>\hollow_knight_Data\Managed\Assembly-CSharp.dll
%USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight
```

下载官方 Windows ZIP，校验 SHA-256 后解压到游戏根目录：

```powershell
$game = 'D:\HK_ver\1432'
$api = '<PATH_TO_API_ZIP>'
$expected = 'A84571DE7DD8E0EA2F2528E132359F6F37A3CD161472C104E19D0C9FEA874E51'

if ((Get-FileHash -LiteralPath $api -Algorithm SHA256).Hash -ne $expected) {
    throw 'Modding API v60 ZIP SHA-256 mismatch'
}

Expand-Archive -LiteralPath $api -DestinationPath $game -Force
New-Item -ItemType Directory -Path "$game\hollow_knight_Data\Managed\Mods" -Force
```

### 安装 DebugMod

Modding API v60 只扫描 `Managed\Mods` 根目录。`DebugMod.dll` 不能放进 `Mods\DebugMod` 子目录。

```powershell
$game = 'D:\HK_ver\1432'
$mod = '<PATH_TO_DEBUGMOD_ZIP>'

Expand-Archive -LiteralPath $mod -DestinationPath "$game\hollow_knight_Data\Managed\Mods" -Force
```

最终路径必须为：

```text
D:\HK_ver\1432\hollow_knight_Data\Managed\Mods\DebugMod.dll
```

安装后可在 `选项 > MODS` 页面切换 DebugMod；重新启用时会重建界面和运行时 Hook。

直接从 1.4.3.2 目录启动，不要从 Steam 库启动：

```powershell
Set-Location -LiteralPath 'D:\HK_ver\1432'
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

`Source\LocalBuildProperties.props` 是忽略提交的本机配置。复制示例后，将路径改为已安装 API v60 的 1.4.3.2 `Managed` 目录：

```powershell
Copy-Item -LiteralPath '.\Source\LocalBuildProperties_example.props' -Destination '.\Source\LocalBuildProperties.props'
dotnet restore '.\DebugMod.sln'
dotnet build '.\DebugMod.sln' -c Release -t:Rebuild
pwsh -NoProfile -File '.\scripts\validate-legacy-1432.ps1' -RequireArtifacts
git diff --check
```

Release 构建会把 DLL、PDB、XML 部署到 `OutputDirectory` 根目录，并生成：

```text
Source\DebugMod-Legacy-1.4.3.2.zip
Source\SHA.txt
Source\VERSION.txt
```

ZIP 只包含 `DebugMod.dll`、`DebugMod.pdb`、`DebugMod.xml` 和 `README.md`。

### 日志、配置和存档状态

```text
Mod 日志：%USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight\ModLog.txt
Unity 日志：%USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight\output_log.txt
全局配置：%USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight\DebugMod.GlobalSettings.json
1432 存档状态：%USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight\DebugModData\Savestates 1.4.3.2
```

1432 存档状态与 1.5.78 的 `Savestates Current Patch` 隔离。不要手工混用两个目录。首次测试请使用空白页，并提前备份整个 LocalLow 目录。

### 卸载与恢复

关闭游戏后删除：

```text
<GAME_DIR>\hollow_knight_Data\Managed\Mods\DebugMod.dll
<GAME_DIR>\hollow_knight_Data\Managed\Mods\DebugMod.pdb
<GAME_DIR>\hollow_knight_Data\Managed\Mods\DebugMod.xml
```

停用 Modding API 时，恢复安装前备份的原版 `Assembly-CSharp.dll`。本机原版 1.4.3.2 DLL 的已记录 SHA-256 为：

```text
B3D718627375DA9EE2363C5D2A6AB1C8792CEC52DE9485172423B03631F2613B
```

恢复 LocalLow 备份会覆盖备份之后产生的游戏进度；默认不自动恢复 LocalLow。

## English

### Download

- Current package: [DebugMod-Legacy-1.4.3.2.zip](https://github.com/wzxnb2333/New.HK.Debug/releases/download/v1.4.10.5-r2/DebugMod-Legacy-1.4.3.2.zip)
- Checksums: [SHA256SUMS.txt](https://github.com/wzxnb2333/New.HK.Debug/releases/download/v1.4.10.5-r2/SHA256SUMS.txt)

| Game version | Branch | Fixed download |
| --- | --- | --- |
| 1.5.12620 / Unity 6 | [`latest`](https://github.com/wzxnb2333/New.HK.Debug/tree/latest) | [DebugMod-Unity6-1.5.12620.zip](https://github.com/wzxnb2333/New.HK.Debug/releases/download/v1.4.10.5-r2/DebugMod-Unity6-1.5.12620.zip) |
| 1.5.78.11833 | [`legacy/1.5.78`](https://github.com/wzxnb2333/New.HK.Debug/tree/legacy/1.5.78) | [DebugMod-Legacy-1.5.78.zip](https://github.com/wzxnb2333/New.HK.Debug/releases/download/v1.4.10.5-r2/DebugMod-Legacy-1.5.78.zip) |
| **1.4.3.2** | [`legacy/1.4.3.2`](https://github.com/wzxnb2333/New.HK.Debug/tree/legacy/1.4.3.2) | [DebugMod-Legacy-1.4.3.2.zip](https://github.com/wzxnb2333/New.HK.Debug/releases/download/v1.4.10.5-r2/DebugMod-Legacy-1.4.3.2.zip) |
| 1.2.2.1 | [`legacy/1.2.2.1`](https://github.com/wzxnb2333/New.HK.Debug/tree/legacy/1.2.2.1) | [DebugMod-Legacy-1.2.2.1.zip](https://github.com/wzxnb2333/New.HK.Debug/releases/download/v1.4.10.5-r2/DebugMod-Legacy-1.2.2.1.zip) |

Packages are not interchangeable.

### Compatibility

- Game: Hollow Knight `1.4.3.2`
- Unity: `2017.4.10f1`
- Modding API: `1.4.3.2-60` (v60)
- Target framework: `.NET Framework 3.5`
- Assembly version: `1.4.10.5`
- In-game version: `1.4.10.5-legacy-1.4.3.2-<hash>`
- Windows API package: [official release](https://github.com/hk-modding/api/releases/tag/1.4.3.2-60)
- API ZIP SHA-256: `A84571DE7DD8E0EA2F2528E132359F6F37A3CD161472C104E19D0C9FEA874E51`

This build supports only Hollow Knight 1.4.3.2 with Modding API v60. It is not compatible with the 1.5.78 or Unity 6 builds.

### Features

- Silksong-style Canvas UI with Gameplay, Items, and Keybinds tabs plus a top save-state toolbar.
- English, Simplified Chinese, and Follow Game language modes.
- Quickslot and file save states, pages, overwrite confirmation, death recovery, and cross-scene restore.
- Reading a file slot copies it to the quickslot and loads it immediately; writing stores the quickslot.
- Hitboxes and enemy overlays remain active when F2 hides the interface.
- Stable cursor while panels are open and in the optional always-visible cursor mode.
- Enemy scan, HP bars, collision display, clone, delete, 9999 HP, console, and information panels.
- Colosseum, Pantheon preloads, bosses, Bench Storage, Collision, and Dreamgate Invulnerability.
- ModInterop, third-party keybinds, custom information panels, `TextButton`, and `ImageButton` remain available.
- DebugMod can be enabled or disabled from the v60 `Options > MODS` page.

### Install and launch

Close the game and back up the original `Assembly-CSharp.dll` and the complete LocalLow directory. Download the official v60 Windows ZIP, verify the SHA-256 above, then extract it to the game root. Modding API v60 scans only the `Managed\Mods` root, so extract the DebugMod ZIP there and keep `DebugMod.dll` out of subdirectories.

After installation, use `Options > MODS` to toggle DebugMod. Re-enabling rebuilds its UI and runtime hooks.

Use the PowerShell commands in the Chinese section to install and launch the exact game build:

```powershell
Set-Location -LiteralPath 'D:\HK_ver\1432'
& '.\hollow_knight.exe'
```

### Build and deploy

`Source\LocalBuildProperties.props` is machine-local and ignored by Git. Copy `LocalBuildProperties_example.props`, point it to the API-patched 1.4.3.2 Managed directory, then run the restore, rebuild, validation, and `git diff --check` commands from the Chinese section.

Release builds deploy `DebugMod.dll`, `DebugMod.pdb`, and `DebugMod.xml` directly to `OutputDirectory`. They also create `Source\DebugMod-Legacy-1.4.3.2.zip`, `Source\SHA.txt`, and `Source\VERSION.txt`.

### Logs, settings, and save states

```text
Mod log: %USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight\ModLog.txt
Unity log: %USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight\output_log.txt
Global settings: %USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight\DebugMod.GlobalSettings.json
1.4.3.2 save states: %USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight\DebugModData\Savestates 1.4.3.2
```

The 1.4.3.2 save-state directory is isolated from the 1.5.78 `Savestates Current Patch` directory. Do not mix them manually.

### Uninstall and restore

Close the game and remove `DebugMod.dll`, `DebugMod.pdb`, and `DebugMod.xml` from `Managed\Mods`. Restore the original `Assembly-CSharp.dll` to disable Modding API. Restoring a LocalLow backup overwrites progress created after that backup.

### Credits

Based on [TheMulhima/HollowKnight.DebugMod](https://github.com/TheMulhima/HollowKnight.DebugMod). All supported builds are maintained at [wzxnb2333/New.HK.Debug](https://github.com/wzxnb2333/New.HK.Debug).
