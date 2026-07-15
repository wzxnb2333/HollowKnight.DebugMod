param(
    [switch]$RequireArtifacts
)

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot

function Assert-File([string]$Path) {
    if (-not (Test-Path -LiteralPath $Path -PathType Leaf)) {
        throw "Required file is missing: $Path"
    }
}

function Assert-Contains([string]$Path, [string]$Text) {
    if (-not (Select-String -LiteralPath $Path -SimpleMatch $Text -Quiet)) {
        throw "$Path is missing: $Text"
    }
}

function Assert-NotContains([string]$Path, [string]$Text) {
    if (Select-String -LiteralPath $Path -SimpleMatch $Text -Quiet) {
        throw "$Path contains unsupported text: $Text"
    }
}

function Assert-NoLocalAbsolutePath([byte[]]$Bytes, [string]$Label) {
    $text = [System.Text.Encoding]::UTF8.GetString($Bytes)
    $match = [regex]::Match(
        $text,
        '(?i)(?:(?<![a-z0-9])[a-z]:(?:\\{1,2}|/(?!/))(?:[a-z0-9_. ()-]+(?:\\{1,2}|/)){1,}[a-z0-9_. ()*-]+|/(?:Users|home|private|tmp|var/folders|mnt/[a-z])/[a-z0-9_. ()/-]+)'
    )
    if ($match.Success) {
        throw "$Label contains a local absolute path: $($match.Value)"
    }
}

function Get-StreamSha256([System.IO.Stream]$Stream) {
    $sha = [System.Security.Cryptography.SHA256]::Create()
    try {
        return ([System.BitConverter]::ToString($sha.ComputeHash($Stream))).Replace("-", "")
    }
    finally {
        $sha.Dispose()
    }
}

Push-Location -LiteralPath $root
try {
    $requiredFiles = @(
        "Source\DebugMod.cs",
        "Source\DebugExport\DebugExport.cs",
        "Source\DebugExport\TopMenuButtons.cs",
        "Source\Helpers\Localization.cs",
        "Source\Helpers\ReflectionHelper.cs",
        "Source\InfoPanels\TogglableInfoPanel.cs",
        "Source\InfoPanels\CustomInfoPanel.cs",
        "Source\Languages\en.json",
        "Source\Languages\zh.json",
        "Source\UI\Canvas\CanvasNode.cs",
        "Source\UI\Canvas\CanvasClipRaycastFilter.cs",
        "Source\UI\MainPanel.cs",
        "Source\UI\SaveStatesPanel.cs",
        "Source\UI\EnemiesPanelView.cs",
        "Source\UI\ConsolePanel.cs",
        "Source\UI\InfoPanelView.cs"
    )
    foreach ($path in $requiredFiles) { Assert-File $path }

    if (Test-Path -LiteralPath "Source\ModMenu.cs") {
        throw "Source\ModMenu.cs must be removed for Modding API v60"
    }

    [xml]$project = Get-Content -Raw -LiteralPath "Source\DebugMod.csproj"
    $targetFrameworks = @($project.Project.PropertyGroup.TargetFramework | Where-Object { $_ })
    if ($targetFrameworks -notcontains "net35") { throw "DebugMod.csproj must target net35" }

    $assemblyVersions = @($project.Project.PropertyGroup.AssemblyVersion | Where-Object { $_ })
    if ($assemblyVersions -notcontains "1.4.10.5") { throw "AssemblyVersion must remain 1.4.10.5" }

    $references = @($project.Project.ItemGroup.Reference.Include) -join "`n"
    foreach ($requiredReference in @("Assembly-CSharp", "UnityEngine.CoreModule")) {
        if ($references -notmatch [regex]::Escape($requiredReference)) {
            throw "Required reference is missing: $requiredReference"
        }
    }
    foreach ($unsupportedReference in @(
        "MMHOOK", "MonoMod", "Newtonsoft.Json", "UnityEngine.InputLegacyModule",
        "netstandard", "TeamCherry.Localization", "BepInEx", "Harmony"
    )) {
        if ($references -match [regex]::Escape($unsupportedReference)) {
            throw "Unsupported project reference: $unsupportedReference"
        }
    }

    $resources = @($project.Project.ItemGroup.EmbeddedResource.Include) -join ";"
    if ($resources -notmatch [regex]::Escape("Images\**\*.png") -or
        $resources -notmatch [regex]::Escape("Languages\**\*.json")) {
        throw "Images and Languages must be embedded resources"
    }

    Assert-Contains "Source\DebugMod.csproj" "DebugMod-Legacy-1.4.3.2.zip"
    Assert-Contains "Source\DebugMod.csproj" 'DestinationFolder="$(OutputDirectory)"'
    Assert-Contains "Source\DebugMod.csproj" '<PathMap>$(MSBuildProjectDirectory)=/src/DebugMod</PathMap>'
    Assert-Contains "Source\DebugMod.csproj" '<EnableSourceLink>false</EnableSourceLink>'
    Assert-Contains ".gitignore" "LocalBuildProperties.props"
    Assert-Contains ".gitignore" "Source/*.zip"
    Assert-Contains "Source\LocalBuildProperties_example.props" "Hollow Knight 1.4.3.2"

    $sourceFiles = @(Get-ChildItem -Recurse -File -LiteralPath "Source" -Filter "*.cs")
    foreach ($file in $sourceFiles) {
        foreach ($unsupportedText in @(
            "IReadOnlyList", "IReadOnlyDictionary", "Array.Empty(", "IsNullOrWhiteSpace(",
            "record struct", "HeroController.SilentInstance", ".ToFsmState =", "ILHook"
        )) {
            Assert-NotContains $file.FullName $unsupportedText
        }
    }

    $allSource = ($sourceFiles | ForEach-Object { Get-Content -Raw -LiteralPath $_.FullName }) -join "`n"
    if ([regex]::IsMatch($allSource, '(?<!Modding\.)ModHooks\.(?!Instance)')) {
        throw "All v60 ModHooks subscriptions must use ModHooks.Instance"
    }
    if ([regex]::IsMatch($allSource, '(?:Vector2|Color)\s*\.Equals\s*\(')) {
        throw "Unity 2017 Vector2/Color comparisons must use Unity operators"
    }

    $debugModSource = Get-Content -Raw -LiteralPath "Source\DebugMod.cs"
    Assert-Contains "Source\DebugMod.cs" "public class DebugMod : Mod<SaveSettings, GlobalSettings>, ITogglableMod"
    Assert-Contains "Source\DebugMod.cs" "legacy-1.4.3.2"
    if ($debugModSource -notmatch 'public static GlobalSettings settings\s*\{' -or
        $debugModSource -notmatch 'settings\s*=\s*GlobalSettings;' -or
        $debugModSource -notmatch 'instance\.GlobalSettings\s*=\s*_settings;') {
        throw "DebugMod.settings must preserve its public property ABI and map the v60 GlobalSettings instance"
    }
    Assert-Contains "Source\DebugMod.cs" "ModHooks.Instance.ApplicationQuitHook += PersistSettings;"
    Assert-Contains "Source\DebugMod.cs" "public void Unload()"
    Assert-Contains "Source\DebugMod.cs" "GUIController.Shutdown();"
    Assert-Contains "Source\DebugMod.cs" "SceneWatcher.Unload();"
    Assert-Contains "Source\DebugMod.cs" "PlayerDeathWatcher.Unload();"
    Assert-Contains "Source\DebugMod.cs" "BindableFunctions.UnsetAlwaysShowCursor();"
    Assert-Contains "Source\DebugMod.cs" "ModHooks.Instance.ApplicationQuitHook -= PersistSettings;"
    Assert-Contains "Source\DebugMod.cs" "On.HeroController.HazardRespawn -= OnHazardRespawn;"
    Assert-Contains "Source\DebugMod.cs" "On.HeroController.Invulnerable -= OnInvulnerable;"
    Assert-Contains "Source\DebugMod.cs" "RestoreRuntimeStateForUnload();"
    Assert-Contains "Source\DebugMod.cs" "global::DebugMod.Hitbox.ShadeSpawnLocation.UnloadAll();"
    if ($debugModSource -notmatch 'InitializeRuntime\(\);\s*_initialized = true;' -or
        $debugModSource -notmatch 'private void InitializeRuntime\(\)[\s\S]*Console\.AddLine\("New session started " \+ DateTime\.Now\);') {
        throw "DebugMod must mark initialization complete only after every initialization step succeeds"
    }
    Assert-Contains "Source\InfoPanel.cs" "internal static void Shutdown()"
    Assert-Contains "Source\GUIController.cs" "InfoPanel.Shutdown();"
    Assert-Contains "Source\Hitbox\ShadeSpawnLocation.cs" "internal static void UnloadAll()"
    Assert-Contains "Source\Hitbox\ShadeSpawnLocation.cs" "private static GameObject Compass"
    Assert-Contains "Source\Hitbox\ShadeSpawnLocation.cs" "UnityEngine.Object.Destroy(Compass);"
    Assert-Contains "Source\Hitbox\ShadeSpawnLocation.cs" "Compass = null;"
    Assert-Contains "Source\Hitbox\ShadeSpawnLocation.cs" "if (Compass == null) return;"
    Assert-Contains "Source\Hitbox\ShadeSpawnLocation.cs" "if (go_ClosestSpawn == null) return;"
    Assert-Contains "Source\SaveStates\SceneWatcher.cs" "public static void Unload()"
    Assert-Contains "Source\PlayerDeathWatcher.cs" "public static void Unload()"
    Assert-Contains "Source\UI\Canvas\CanvasTextField.cs" "internal static void UnloadHook()"
    Assert-Contains "Source\DebugMod.cs" "SaveGlobalSettings();"
    Assert-Contains "Source\DebugMod.cs" "GetPreloadNames()"
    Assert-Contains "Source\DebugMod.cs" "AddTopMenuContent"
    Assert-Contains "Source\DebugMod.cs" "struct BindableAction"
    Assert-NotContains "Source\DebugMod.cs" "IGlobalSettings<"
    Assert-NotContains "Source\DebugMod.cs" "ILocalSettings<"
    Assert-NotContains "Source\DebugMod.cs" "ICustomMenuMod"

    Assert-Contains "Source\Settings.cs" "class SaveSettings : ModSettings"
    Assert-Contains "Source\Settings.cs" "class GlobalSettings : ModSettings"
    Assert-Contains "Source\Settings.cs" "UiLanguage"
    Assert-Contains "Source\Settings.cs" "MainPanelCurrentTab"
    Assert-Contains "Source\Settings.cs" "SaveStatePanelExpanded"
    Assert-Contains "Source\Settings.cs" "AllUiSuppressed"

    Assert-Contains "Source\MonoBehaviours\TimeScale.cs" "On.GameManager.FreezeMoment_float_float_float_float"
    Assert-Contains "Source\MonoBehaviours\TimeScale.cs" '"timeSlowedCount"'
    Assert-Contains "Source\MonoBehaviours\TimeScale.cs" "yield return orig(self);"
    Assert-Contains "Source\MonoBehaviours\TimeScale.cs" "waitTime / DebugMod.CurrentTimeScale"
    Assert-Contains "Source\MonoBehaviours\TimeScale.cs" "yield return orig(self, rampDownTime, scaledWaitTime, rampUpTime, targetSpeed);"
    Assert-Contains "Source\MonoBehaviours\TimeScale.cs" "TimeController.GenericTimeScale"
    Assert-Contains "Source\MonoBehaviours\TimeScale.cs" "private static float baseGameTimeScale"
    Assert-Contains "Source\MonoBehaviours\TimeScale.cs" "internal static void SetMultiplier(float multiplier)"
    Assert-Contains "Source\MonoBehaviours\TimeScale.cs" "GetTimeSlowedCount(self) > 1"
    Assert-Contains "Source\MonoBehaviours\TimeScale.cs" "newTimeScale = Mathf.Min(newTimeScale, GetBaseGenericTimeScale());"
    Assert-Contains "Source\MonoBehaviours\TimeScale.cs" "multiplier = Mathf.Max(0f, multiplier);"
    Assert-Contains "Source\MonoBehaviours\TimeScale.cs" "ScheduleDestroyIfInactive"
    Assert-Contains "Source\MonoBehaviours\TimeScale.cs" "if (!DebugMod.TimeScaleActive)"
    Assert-NotContains "Source\MonoBehaviours\TimeScale.cs" "SetTimeSlowedCount"
    Assert-NotContains "Source\MonoBehaviours\TimeScale.cs" "private IEnumerator SetTimeScale("
    Assert-NotContains "Source\MonoBehaviours\TimeScale.cs" 'GetField("TimeSlowed"'
    Assert-NotContains "Source\MonoBehaviours\TimeScale.cs" "float lastTimeScale = Time.timeScale;"
    Assert-Contains "Source\BindableFunctions\GameplayAltering.cs" "TimeScale.SetMultiplier(newScale);"
    Assert-Contains "Source\BindableFunctions\GameplayAltering.cs" ".ScheduleDestroyIfInactive();"
    Assert-Contains "Source\BindableFunctions\Misc.cs" "TimeScale.SetMultiplier(0f);"
    Assert-Contains "Source\BindableFunctions\Misc.cs" "TimeScale.SetMultiplier(TimeScaleDuringFrameAdvance);"
    Assert-Contains "Source\BindableFunctions\Misc.cs" ".ScheduleDestroyIfInactive();"

    $timeScaleSource = Get-Content -Raw -LiteralPath "Source\MonoBehaviours\TimeScale.cs"
    if ($timeScaleSource -notmatch '(?s)internal static void SetMultiplier\(float multiplier\)\s*\{\s*multiplier = Mathf\.Max\(0f, multiplier\);\s*DebugMod\.CurrentTimeScale = multiplier;\s*TimeController\.GenericTimeScale = baseGameTimeScale \* multiplier;\s*\}') {
        throw "SetMultiplier must clamp and synchronously update CurrentTimeScale and GenericTimeScale"
    }
    Assert-Contains "Source\BindableFunctions\Visual.cs" "On.InputHandler.OnGUI"
    Assert-Contains "Source\BindableFunctions\Visual.cs" "ModHooks.Instance.CursorHook"
    Assert-Contains "Source\Hitbox\HitboxViewer.cs" "ModHooks.Instance.ColliderCreateHook"
    Assert-Contains "Source\GUIController.cs" "int requestedHitboxState = DebugMod.settings.ShowHitBoxes;"
    Assert-NotContains "Source\GUIController.cs" "int requestedHitboxState = AllUiSuppressed ? 0 : DebugMod.settings.ShowHitBoxes;"

    Assert-Contains "Source\Helpers\Localization.cs" "global::Language.Language.CurrentLanguage()"
    Assert-Contains "Source\UI\MainPanel.cs" 'public const string GameplayTab = "Gameplay";'
    Assert-Contains "Source\UI\MainPanel.cs" 'public const string ItemsTab = "Items";'
    Assert-Contains "Source\UI\MainPanel.cs" 'public const string KeybindsTab = "Keybinds";'
    Assert-Contains "Source\UI\SaveStatesPanel.cs" "SAVESTATE_FILE_READ"
    Assert-Contains "Source\UI\SaveStatesPanel.cs" "SAVESTATE_FILE_WRITE"
    Assert-Contains "Source\UI\Canvas\CanvasNode.cs" "gameObject.AddComponent<CanvasClipRaycastFilter>()"
    Assert-Contains "Source\UI\Canvas\CanvasNode.cs" "if (xMin >= xMax || yMin >= yMax)"
    Assert-Contains "Source\UI\Canvas\CanvasNode.cs" "if (bounds.width <= 0f || bounds.height <= 0f) return false;"
    Assert-Contains "Source\InfoPanel.cs" "ResetLegacyPanels();"
    Assert-Contains "Source\InfoPanel.cs" "BuiltLegacyPanels.Clear();"
    Assert-Contains "Source\UI\MainPanel.cs" 'imageButton.ButtonImage.name + " " + buttonIndex'
    Assert-Contains "Source\UI\MainPanel.cs" "Unsupported TopMenuButton type:"

    $guiController = Get-Content -Raw -LiteralPath "Source\GUIController.cs"
    if ($guiController -notmatch 'AdditionalBindMethods\.TryGetValue\(bindName, out methodData\)\s*\|\|\s*DebugMod\.bindMethods\.TryGetValue\(bindName, out methodData\)') {
        throw "Keyboard and UI execution must give duplicate third-party keybinds the same priority"
    }

    Assert-Contains "Source\SaveStates\SaveStateManager.cs" '"Savestates 1.4.3.2"'
    Assert-Contains "Source\SaveStates\SaveStateManager.cs" "ReadFileSlotToQuickState"
    Assert-Contains "Source\SaveStates\SaveStateManager.cs" "WriteQuickStateToFile"
    $saveManager = Get-Content -Raw -LiteralPath "Source\SaveStates\SaveStateManager.cs"
    if ($saveManager -notmatch 'quickState\.data\s*=\s*state\.DeepCopy\(\);\s*quickState\.LoadTempState\(\);') {
        throw "Reading a file slot must update and immediately load the quickslot"
    }
    if ($saveManager -notmatch 'private void SaveCoroHelper\(SaveStateType stateType\)\s*\{\s*if \(SaveState\.loadingSavestate\)\s*\{[^}]*return;[^}]*\}\s*switch') {
        throw "File-slot writes must reject an active savestate load before SaveCoroHelper mutates a slot"
    }

    $saveState = Get-Content -Raw -LiteralPath "Source\SaveStates\SaveState.cs"
    if ($saveState -notmatch 'public bool LoadTempState\(bool loadDuped = false\)') {
        throw "LoadTempState must report whether a load actually started"
    }
    if ($saveState -notmatch 'if \(loadingSavestate\)\s*\{[^}]*return false;[^}]*\}[\s\S]*?overrideLoadLockout') {
        throw "The active-load mutex must take priority over overrideLoadLockout"
    }
    if ([regex]::Matches($saveState, 'loadingSavestate\s*=\s*false;').Count -ne 1 -or
        $saveState -notmatch 'finally\s*\{[\s\S]*?loadingSavestate\s*=\s*false;[\s\S]*?\}') {
        throw "loadingSavestate must only be released by the load coroutine finally block"
    }
    if ($saveState -notmatch 'finally\s*\{[\s\S]*?isPanthState\s*=\s*false;[\s\S]*?loadingSavestate\s*=\s*false;[\s\S]*?\}') {
        throw "The load coroutine finally block must clear the pantheon state before releasing the load mutex"
    }
    if ($saveManager -notmatch 'LoadCoroHelper[\s\S]*?if \(SaveState\.loadingSavestate\)[\s\S]*?return;[\s\S]*?quickState\.data\s*=') {
        throw "File-slot selection must reject replacing quickState.data during an active load"
    }
    if ($saveManager -notmatch 'ReadFileSlotToQuickState[\s\S]*?if \(SaveState\.loadingSavestate\)[\s\S]*?return;[\s\S]*?quickState\.data\s*=') {
        throw "Direct file-slot reads must reject replacing quickState.data during an active load"
    }

    Assert-Contains "Source\SaveStates\ColoSaveState.cs" 'arena4.Transitions.First(tr => tr.EventName == "FINISHED").ToState = reset1.Name;'

    if ($debugModSource -notmatch 'stateOnDeath[\s\S]*?PlayerData\.instance\.health - damage <= 0[\s\S]*?saveStateManager\.LoadSaveState\(SaveStateType\.Memory\)[\s\S]*?return 0;') {
        throw "Lethal damage may only be cancelled when the quick savestate load starts"
    }

    $cheatsSource = Get-Content -Raw -LiteralPath "Source\BindableFunctions\Cheats.cs"
    if ($cheatsSource -notmatch 'HeroBox heroBox = Object\.FindObjectOfType<HeroBox>\(\);\s*if \(heroBox != null\)') {
        throw "Dreamgate invulnerability must tolerate an already-disabled HeroBox"
    }

    Assert-Contains "Source\BindableFunctions\Cheats.cs" "Toggle Bench Storage"
    Assert-Contains "Source\BindableFunctions\Cheats.cs" "Toggle Collision"
    Assert-Contains "Source\BindableFunctions\Cheats.cs" "Dreamgate Invulnerability"
    Assert-Contains "Source\DebugExport\DebugExport.cs" "[ModExportName(nameof(DebugMod))]"
    Assert-Contains "Source\DebugExport\TopMenuButtons.cs" "class TextButton"
    Assert-Contains "Source\DebugExport\TopMenuButtons.cs" "class ImageButton"
    Assert-Contains "Source\InfoPanel.cs" "public static void AddInfoPanel(string Name, TogglableInfoPanel p)"

    $en = Get-Content -Raw -Encoding UTF8 -LiteralPath "Source\Languages\en.json" | ConvertFrom-Json -AsHashtable
    $zh = Get-Content -Raw -Encoding UTF8 -LiteralPath "Source\Languages\zh.json" | ConvertFrom-Json -AsHashtable
    $bindableMatches = [regex]::Matches(
        $allSource,
        '(?m)^\s*\[BindableMethod\([^\r\n]*?\bname\s*=\s*"((?:\\.|[^"\\])*)"'
    )
    $bindableNames = @($bindableMatches | ForEach-Object {
        ('"' + $_.Groups[1].Value + '"') | ConvertFrom-Json
    } | Sort-Object -Unique)
    if ($bindableNames.Count -eq 0) {
        throw "No BindableMethod names were discovered"
    }
    foreach ($name in $bindableNames) {
        if (-not $en.ContainsKey($name) -or -not $zh.ContainsKey($name)) {
            throw "BindableMethod is missing from a language dictionary: $name"
        }
    }
    $missingChinese = @($en.Keys | Where-Object { -not $zh.ContainsKey($_) })
    $missingEnglish = @($zh.Keys | Where-Object { -not $en.ContainsKey($_) })
    if ($missingChinese.Count -or $missingEnglish.Count) {
        throw "Language dictionaries have different keys"
    }
    $expectedEnglish = @{
        "Dreamgate Invulnerability" = "Dreamgate Invulnerability"
        "Toggle Bench Storage" = "Toggle Bench Storage"
        "Toggle Collision" = "Toggle Collision"
    }
    $expectedChinese = @{
        "Dreamgate Invulnerability" = "无敌"
        "Toggle Bench Storage" = "切换长椅存储"
        "Toggle Collision" = "切换碰撞"
    }
    foreach ($key in $expectedEnglish.Keys) {
        if ($en[$key] -ne $expectedEnglish[$key] -or $zh[$key] -ne $expectedChinese[$key]) {
            throw "Language dictionaries have an invalid translation for: $key"
        }
    }

    foreach ($text in @(
        "1.4.3.2", "2017.4.10f1", "Modding API", "v60", ".NET Framework 3.5",
        "DebugMod-Legacy-1.4.3.2.zip", "ModLog.txt", "output_log.txt", "MODS",
        "DebugMod.GlobalSettings.json", "Savestates 1.4.3.2",
        "A84571DE7DD8E0EA2F2528E132359F6F37A3CD161472C104E19D0C9FEA874E51",
        "B3D718627375DA9EE2363C5D2A6AB1C8792CEC52DE9485172423B03631F2613B",
        "hollow_knight.exe", "卸载与恢复", "Uninstall and restore"
    )) {
        Assert-Contains "README.md" $text
    }

    if ($RequireArtifacts) {
        $archivePath = "Source\DebugMod-Legacy-1.4.3.2.zip"
        $buildDll = "Source\bin\Release\DebugMod.dll"
        $buildXml = "Source\bin\Release\DebugMod.xml"
        $pdbPath = "Source\bin\Release\DebugMod.pdb"
        $trackedDll = "DebugMod\DebugMod.dll"
        $trackedXml = "DebugMod\DebugMod.xml"
        foreach ($path in @(
            $archivePath, $buildDll, $buildXml, $pdbPath, $trackedDll, $trackedXml,
            "Source\SHA.txt", "Source\VERSION.txt"
        )) {
            Assert-File $path
        }

        Assert-NoLocalAbsolutePath ([System.IO.File]::ReadAllBytes((Resolve-Path -LiteralPath $pdbPath))) $pdbPath

        Add-Type -AssemblyName System.IO.Compression.FileSystem
        $archive = [System.IO.Compression.ZipFile]::OpenRead((Resolve-Path -LiteralPath $archivePath))
        try {
            $actualEntries = @($archive.Entries.Name | Sort-Object)
            $expectedEntries = @("DebugMod.dll", "DebugMod.pdb", "DebugMod.xml", "README.md") | Sort-Object
            if (Compare-Object $expectedEntries $actualEntries) {
                throw "Legacy 1.4.3.2 ZIP has unexpected contents"
            }

            foreach ($entry in $archive.Entries | Where-Object { $_.Name -ne "README.md" }) {
                $stream = $entry.Open()
                $memory = New-Object System.IO.MemoryStream
                try {
                    $stream.CopyTo($memory)
                    Assert-NoLocalAbsolutePath $memory.ToArray() "$archivePath::$($entry.FullName)"
                }
                finally {
                    $memory.Dispose()
                    $stream.Dispose()
                }
            }

            $dllEntry = $archive.Entries | Where-Object { $_.Name -eq "DebugMod.dll" }
            $dllStream = $dllEntry.Open()
            try { $zipDllHash = Get-StreamSha256 $dllStream } finally { $dllStream.Dispose() }

            $readmeEntry = $archive.Entries | Where-Object { $_.Name -eq "README.md" }
            $readmeStream = $readmeEntry.Open()
            try {
                $reader = New-Object System.IO.StreamReader($readmeStream)
                try { $zipReadme = $reader.ReadToEnd() } finally { $reader.Dispose() }
            }
            finally {
                $readmeStream.Dispose()
            }
            $repositoryReadme = Get-Content -Raw -LiteralPath "README.md"
            if ($zipReadme.Replace("`r`n", "`n") -ne $repositoryReadme.Replace("`r`n", "`n")) {
                throw "ZIP README.md does not match the repository README.md"
            }
        }
        finally {
            $archive.Dispose()
        }

        $shaLine = (Get-Content -LiteralPath "Source\SHA.txt" -TotalCount 1).Trim()
        $expectedHash = ($shaLine -split '\s+')[0]
        $actualHash = (Get-FileHash -LiteralPath $archivePath -Algorithm SHA256).Hash
        if ($expectedHash -ne $actualHash) { throw "SHA.txt does not match the Legacy ZIP" }
        if ((Get-Content -Raw -LiteralPath "Source\VERSION.txt").Trim() -ne "1.4.10.5") {
            throw "VERSION.txt must contain 1.4.10.5"
        }

        $assemblyName = [System.Reflection.AssemblyName]::GetAssemblyName((Resolve-Path -LiteralPath $buildDll))
        if ($assemblyName.Version.ToString() -ne "1.4.10.5") {
            throw "Built assembly version must be 1.4.10.5"
        }

        [xml]$localBuild = Get-Content -Raw -LiteralPath "Source\LocalBuildProperties.props"
        $managedDirectory = [string]$localBuild.Project.PropertyGroup.HollowKnightFolder
        $outputDirectory = [string]$localBuild.Project.PropertyGroup.OutputDirectory
        $apiAssembly = Join-Path $managedDirectory "Assembly-CSharp.dll"
        Assert-File $apiAssembly
        if ((Get-FileHash -LiteralPath $apiAssembly -Algorithm SHA256).Hash -ne
            "64D3D08CDC1A087A92D098ED3491AAE8BCE904425403B435A2F76E71C4BFDF59") {
            throw "Assembly-CSharp.dll is not the expected official Modding API v60 build"
        }

        $apiRuntimeAssembly = [System.Reflection.Assembly]::LoadFrom($apiAssembly)
        [System.Reflection.Assembly]::LoadFrom((Join-Path $managedDirectory "UnityEngine.CoreModule.dll")) | Out-Null
        $assembly = [System.Reflection.Assembly]::LoadFile((Resolve-Path -LiteralPath $buildDll))
        $assemblyReferences = @($assembly.GetReferencedAssemblies())
        $debugModType = $assembly.GetType("DebugMod.DebugMod", $true)
        $togglableModType = $apiRuntimeAssembly.GetType("Modding.ITogglableMod", $true)
        if (-not $togglableModType.IsAssignableFrom($debugModType) -or
            -not $debugModType.GetMethod("Unload", [System.Type]::EmptyTypes)) {
            throw "Built DebugMod must implement the v60 ITogglableMod contract"
        }
        $settingsProperty = $debugModType.GetProperty(
            "settings",
            [System.Reflection.BindingFlags]::Public -bor [System.Reflection.BindingFlags]::Static
        )
        $settingsGetter = if ($settingsProperty) { $settingsProperty.GetGetMethod() } else { $null }
        $settingsSetter = if ($settingsProperty) { $settingsProperty.GetSetMethod() } else { $null }
        if (-not $settingsGetter -or -not $settingsSetter -or
            -not $settingsGetter.IsStatic -or -not $settingsSetter.IsStatic) {
            throw "Built DebugMod.settings must expose public static get_settings and set_settings accessors"
        }
        $mscorlibReference = $assemblyReferences | Where-Object { $_.Name -eq "mscorlib" } | Select-Object -First 1
        $systemCoreReference = $assemblyReferences | Where-Object { $_.Name -eq "System.Core" } | Select-Object -First 1
        if (-not $mscorlibReference -or $mscorlibReference.Version.Major -ne 2 -or
            -not $systemCoreReference -or $systemCoreReference.Version.ToString() -ne "3.5.0.0") {
            throw "Built assembly must reference the .NET Framework 3.5 runtime assemblies"
        }

        $referencedAssemblies = @($assemblyReferences.Name)
        if ($referencedAssemblies -notcontains "UnityEngine.CoreModule") {
            throw "UnityEngine.Input must resolve through UnityEngine.CoreModule on 1.4.3.2"
        }
        foreach ($unsupportedAssembly in @(
            "UnityEngine.InputLegacyModule", "MMHOOK_Assembly-CSharp", "MonoMod.RuntimeDetour",
            "MonoMod.Utils", "netstandard", "TeamCherry.Localization"
        )) {
            if ($referencedAssemblies -contains $unsupportedAssembly) {
                throw "Built assembly has unsupported reference: $unsupportedAssembly"
            }
        }

        $buildDllHash = (Get-FileHash -LiteralPath $buildDll -Algorithm SHA256).Hash
        if ($zipDllHash -ne $buildDllHash) { throw "ZIP DLL does not match the Release DLL" }
        if ((Get-FileHash -LiteralPath $trackedDll -Algorithm SHA256).Hash -ne $buildDllHash) {
            throw "Tracked DebugMod.dll does not match the Release DLL"
        }
        if ((Get-FileHash -LiteralPath $trackedXml -Algorithm SHA256).Hash -ne
            (Get-FileHash -LiteralPath $buildXml -Algorithm SHA256).Hash) {
            throw "Tracked DebugMod.xml does not match the Release XML"
        }

        foreach ($name in @("DebugMod.dll", "DebugMod.pdb", "DebugMod.xml")) {
            Assert-File (Join-Path $outputDirectory $name)
        }
        $deployedDllHash = (Get-FileHash -LiteralPath (Join-Path $outputDirectory "DebugMod.dll") -Algorithm SHA256).Hash
        if ($deployedDllHash -ne $buildDllHash) { throw "Deployed DLL does not match the Release DLL" }
        if ((Get-FileHash -LiteralPath (Join-Path $outputDirectory "DebugMod.xml") -Algorithm SHA256).Hash -ne
            (Get-FileHash -LiteralPath $buildXml -Algorithm SHA256).Hash) {
            throw "Deployed XML does not match the Release XML"
        }
    }

    "Legacy 1.4.3.2 validation passed"
}
finally {
    Pop-Location
}
