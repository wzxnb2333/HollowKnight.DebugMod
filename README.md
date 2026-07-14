# DebugMod Legacy 1.5.78

[中文](#中文) | [English](#english)

## 中文

### 兼容环境

- 游戏：Hollow Knight `1.5.78.11833`
- Unity：`2020.2.2f1`
- Modding API：`v77`（Windows 包 SHA-256：`bc9f0db3d0916b05cd5a2420bb602fb1b239ce3ff6c289fd84bffb682fb8f1d6`）
- 目标框架：`.NET Framework 4.7.2`
- DebugMod 程序集版本：`1.4.10.5`，游戏内版本带有 `legacy-1.5.78` 标识

本分支只用于上述旧版环境，不能用于 Unity 6 版本。

### 路径约定

```text
游戏目录：<LEGACY_GAME_DIR>
引用目录：<LEGACY_GAME_DIR>\hollow_knight_Data\Managed
Mod 目录：<LEGACY_GAME_DIR>\hollow_knight_Data\Managed\Mods\DebugMod
数据目录：%USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight
备份目录：<BACKUP_DIR>
```

### 安装与启动

1. 关闭游戏。安装 Modding API 前先备份游戏文件和 LocalLow 数据。
2. 将校验通过的 Modding API v77 Windows 包内容复制到 `hollow_knight_Data\Managed`，覆盖同名文件。
3. 将 `DebugMod-Legacy-1.5.78.zip` 中的 `DebugMod.dll`、`DebugMod.pdb`、`DebugMod.xml` 和 `README.md` 解压到 `hollow_knight_Data\Managed\Mods\DebugMod`。
4. 直接启动旧版可执行文件，不要通过 Steam 启动：

```powershell
$game = '<LEGACY_GAME_DIR>'
Set-Location -LiteralPath $game
& '.\hollow_knight.exe'
```

### 构建与部署

`Source\LocalBuildProperties.props` 是本机配置，不提交到版本库。首次配置可复制示例文件并按需修改：

```powershell
Copy-Item -LiteralPath '.\Source\LocalBuildProperties_example.props' -Destination '.\Source\LocalBuildProperties.props'
pwsh -NoProfile -File '.\scripts\validate-legacy-migration.ps1'
dotnet restore '.\DebugMod.sln'
dotnet build '.\DebugMod.sln' -c Release
pwsh -NoProfile -File '.\scripts\validate-legacy-migration.ps1' -RequireArtifacts
```

Release 构建会：

- 部署 DLL、PDB、XML 到 `$(OutputDirectory)\DebugMod`；
- 生成 `Source\DebugMod-Legacy-1.5.78.zip`；
- 生成 `Source\SHA.txt` 和 `Source\VERSION.txt`。

### 日志、配置与存档状态

```text
Mod 日志：%USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight\ModLog.txt
Unity 日志：%USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight\Player.log
全局配置：%USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight\DebugMod.GlobalSettings.json
存档状态：%USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight\DebugModData\Savestates Current Patch
```

旧版和其他 DebugMod 版本继续共用 `DebugModData\Savestates Current Patch`。不同版本的字段可能不兼容；不要迁移、批量改写或删除现有文件。首次验证请使用空白页，不要使用重要状态，并在测试前备份整个 LocalLow 目录。

### 卸载与恢复

关闭游戏后删除 `hollow_knight_Data\Managed\Mods\DebugMod`。若要停用 Modding API，将备份中的原始 `Assembly-CSharp.dll` 和 `mscorlib.dll` 恢复到 Managed 目录：

```powershell
$game = '<LEGACY_GAME_DIR>'
$backup = '<BACKUP_DIR>'
Remove-Item -LiteralPath "$game\hollow_knight_Data\Managed\Mods\DebugMod" -Recurse -Force -ErrorAction SilentlyContinue
Copy-Item -LiteralPath "$backup\game-files\Assembly-CSharp.dll" -Destination "$game\hollow_knight_Data\Managed\Assembly-CSharp.dll" -Force
Copy-Item -LiteralPath "$backup\game-files\mscorlib.dll" -Destination "$game\hollow_knight_Data\Managed\mscorlib.dll" -Force
```

需要完全干净的游戏目录时，重新下载该 depot。只有明确要回退所有存档和设置时，才将 `LocalLow-Hollow-Knight` 复制回数据目录；该操作会覆盖备份之后产生的进度。

## English

### Compatibility

- Game: Hollow Knight `1.5.78.11833`
- Unity: `2020.2.2f1`
- Modding API: `v77` (Windows package SHA-256: `bc9f0db3d0916b05cd5a2420bb602fb1b239ce3ff6c289fd84bffb682fb8f1d6`)
- Target framework: `.NET Framework 4.7.2`
- DebugMod assembly version: `1.4.10.5`; the in-game version includes `legacy-1.5.78`

This branch is only for the legacy environment above. It is not compatible with the Unity 6 build.

### Path conventions

```text
Game: <LEGACY_GAME_DIR>
References: <LEGACY_GAME_DIR>\hollow_knight_Data\Managed
Mod: <LEGACY_GAME_DIR>\hollow_knight_Data\Managed\Mods\DebugMod
Data: %USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight
Backup: <BACKUP_DIR>
```

### Install and launch

1. Close the game. Back up the game files and LocalLow data before installing Modding API.
2. Copy the verified Modding API v77 Windows package into `hollow_knight_Data\Managed` and overwrite matching files.
3. Extract `DebugMod.dll`, `DebugMod.pdb`, `DebugMod.xml`, and `README.md` from `DebugMod-Legacy-1.5.78.zip` into `hollow_knight_Data\Managed\Mods\DebugMod`.
4. Start the legacy executable directly, not through Steam:

```powershell
$game = '<LEGACY_GAME_DIR>'
Set-Location -LiteralPath $game
& '.\hollow_knight.exe'
```

### Build and deploy

`Source\LocalBuildProperties.props` is machine-local and must stay untracked. Copy the example once and adjust it when required:

```powershell
Copy-Item -LiteralPath '.\Source\LocalBuildProperties_example.props' -Destination '.\Source\LocalBuildProperties.props'
pwsh -NoProfile -File '.\scripts\validate-legacy-migration.ps1'
dotnet restore '.\DebugMod.sln'
dotnet build '.\DebugMod.sln' -c Release
pwsh -NoProfile -File '.\scripts\validate-legacy-migration.ps1' -RequireArtifacts
```

Release builds deploy DLL/PDB/XML to `$(OutputDirectory)\DebugMod` and create:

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
```

The legacy and other DebugMod builds share `DebugModData\Savestates Current Patch`. Fields may differ between versions. Do not migrate, rewrite, or delete existing files automatically. Use an empty page for initial testing, avoid important states, and back up the complete LocalLow directory first.

### Uninstall and restore

Close the game and remove `hollow_knight_Data\Managed\Mods\DebugMod`. To disable Modding API, restore the backed-up original `Assembly-CSharp.dll` and `mscorlib.dll` with the PowerShell commands in the Chinese section. Re-download the depot for a completely clean game directory. Restore `LocalLow-Hollow-Knight` only when rolling back all saves and settings because doing so overwrites progress created after the backup.

### Upstream credits

Original DebugMod contributors include Seanpr, 56, The Embraced One, KDT, Mulhima, Cerpin, DemoJameson, Magnetic Pizza, jhearom, pseudorandomhk, Flib, flukebull, SFGrenade, and other project contributors.
