param([switch]$RequireArtifacts)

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

Push-Location -LiteralPath $root
try {
    foreach ($path in @(
        "Source\DebugMod.cs",
        "Source\Settings.cs",
        "Source\Helpers\Localization.cs",
        "Source\GUIController.cs",
        "Source\InfoPanel.cs",
        "Source\MonoBehaviours\TimeScale.cs",
        "Source\BindableFunctions\Misc.cs",
        "Source\Languages\en.json",
        "Source\Languages\zh.json",
        "Source\LocalBuildProperties_example.props"
    )) { Assert-File $path }

    [xml]$project = Get-Content -Raw -LiteralPath "Source\DebugMod.csproj"
    $targetFrameworks = @($project.Project.PropertyGroup.TargetFramework | Where-Object { $_ })
    if ($targetFrameworks -notcontains "net35") { throw "DebugMod.csproj must target net35" }

    $allowedReferences = @(
        "Assembly-CSharp", "Assembly-CSharp-firstpass", "PlayMaker", "UnityEngine",
        "UnityEngine.UI", "mscorlib", "System", "System.Core"
    )
    $references = @($project.Project.ItemGroup.Reference | Where-Object { $_.Include })
    $referenceNames = @($references | ForEach-Object { ([string]$_.Include -split ',')[0] })
    foreach ($name in $allowedReferences) {
        if ($referenceNames -notcontains $name) { throw "Required 1.2.2.1 project reference is missing: $name" }
    }
    foreach ($name in $referenceNames) {
        if ($allowedReferences -notcontains $name) { throw "Unsupported 1.2.2.1 project reference: $name" }
    }
    foreach ($reference in $references) {
        if ([string]$reference.HintPath -notmatch '^\$\(HollowKnightFolder\)\\') {
            throw "Project reference must come from HollowKnightFolder: $($reference.Include)"
        }
    }

    Assert-Contains "Source\LocalBuildProperties_example.props" "Hollow Knight 1.2.2.1"
    Assert-Contains ".gitignore" "LocalBuildProperties.props"
    if (git ls-files --error-unmatch "Source/LocalBuildProperties.props" 2>$null) {
        throw "Source/LocalBuildProperties.props must remain untracked"
    }

    $sourceFiles = @(Get-ChildItem -Recurse -File -LiteralPath "Source" -Filter "*.cs")
    foreach ($file in $sourceFiles) {
        foreach ($unsupportedText in @(
            "Newtonsoft", "MonoMod", "MMHOOK", "JetBrains", "ValueTupleBridge",
            "ModInterop", "Vector2Int", "TimeController", "QuitToMenu",
            "SceneAdditiveLoadConditional", "LoadedBoss", "DamageEnemies",
            "InputHandler.Instance", "OnFinishedSceneTransition", "MenuButtonList", "EventRegister",
            "InvalidDataException"
        )) { Assert-NotContains $file.FullName $unsupportedText }
    }
    $allSource = ($sourceFiles | ForEach-Object { Get-Content -Raw -LiteralPath $_.FullName }) -join "`n"
    if ($allSource -match '\bOn\.') { throw "Source contains unsupported runtime detours" }
    if ($allSource -match '\bHealthManager\b') { throw "Source contains unsupported HealthManager references" }
    if ($allSource -match '\bBossSequenceController\b') { throw "Source contains unsupported Godmaster references" }
    if ($allSource -match '(?:List|IEnumerable|Dictionary)<\s*\(' -or $allSource -match 'foreach\s*\(\s*\(') {
        throw "Source contains runtime tuple syntax"
    }

    Assert-Contains "Source\DebugMod.cs" "public class DebugMod : Mod, ITogglableMod"
    foreach ($unsupportedText in @("GetPreloadNames", "preloadedObjects", "GlobalSettings.json")) {
        Assert-NotContains "Source\DebugMod.cs" $unsupportedText
    }
    Assert-Contains "Source\DebugMod.cs" "ModHooks.Instance"
    Assert-Contains "Source\DebugMod.cs" "SceneManager.activeSceneChanged"
    Assert-Contains "Source\DebugMod.cs" "public void Unload()"
    Assert-Contains "Source\DebugMod.cs" "Object.FindObjectOfType<HeroController>()"

    Assert-Contains "Source\Settings.cs" 'Settings 1.2.2.1.json'
    Assert-Contains "Source\Settings.cs" '.corrupt-'
    Assert-Contains "Source\Settings.cs" 'File.Replace('
    Assert-Contains "Source\Settings.cs" 'TryBackupCorruptFile'
    Assert-Contains "Source\Settings.cs" 'class KeyBindEntry'
    Assert-Contains "Source\Settings.cs" 'int KeyCode'
    foreach ($field in @(
        "ConsoleVisible", "EnemiesPanelVisible", "HelpPanelVisible", "InfoPanelVisible",
        "MinInfoPanelVisible", "CurrentInfoPanelName", "SaveStatePanelVisible",
        "SaveStatePanelExpanded", "TopMenuVisible", "AllUiSuppressed", "UiLanguage",
        "MainPanelCurrentTab", "FirstRun", "NumPadForSaveStates", "ShowHitBoxes",
        "MaxSaveStates", "MaxSavePages", "AmountToMove", "NoClipSpeedModifier",
        "ShowCursorWhileUnpaused", "SaveStateGlitchFixes", "ClearSaveStatePanel", "PanthLoadDelay"
    )) { Assert-Contains "Source\Settings.cs" $field }
    Assert-NotContains "Source\Settings.cs" "IModSettings"
    Assert-NotContains "Source\Settings.cs" "DebugMod.GlobalSettings.json"

    Assert-Contains "Source\Helpers\Localization.cs" "CurrentLanguage()"
    Assert-Contains "Source\Helpers\Localization.cs" "Languages.en.json"
    Assert-Contains "Source\Helpers\Localization.cs" "Languages.zh.json"
    Assert-Contains "Source\Helpers\Localization.cs" "ParseFlatStringTable"
    Assert-Contains "Source\Helpers\Localization.cs" "Unexpected text after localization table"
    Assert-NotContains "Source\UI\Canvas\CanvasTextField.cs" "On.InControl.HollowKnightInputModule"
    Assert-Contains "Source\UI\Canvas\CanvasTextField.cs" "inputWasEnabled"
    Assert-Contains "Source\UI\Canvas\CanvasTextField.cs" "RestoreInput()"

    Assert-Contains "Source\BindableFunctions\Visual.cs" "ModHooks.Instance.CursorHook"
    Assert-Contains "Source\GUIController.cs" "Cursor.visible = true;"
    Assert-Contains "Source\GUIController.cs" "int requestedHitboxState = DebugMod.settings.ShowHitBoxes;"
    Assert-NotContains "Source\GUIController.cs" "AllUiSuppressed ? 0"
    Assert-Contains "Source\MonoBehaviours\TimeScale.cs" "Time.timeScale"
    Assert-Contains "Source\MonoBehaviours\TimeScale.cs" "Time.timeScale = 1f;"
    Assert-NotContains "Source\BindableFunctions\Misc.cs" "SaveLevelState"
    Assert-NotContains "Source\BindableFunctions\Misc.cs" 'name = "Refresh Scene Data"'
    Assert-NotContains "Source\BindableFunctions\Misc.cs" 'name = "Block Scene Data Changes"'

    if (Test-Path -LiteralPath "Source\SaveStates\PanthSaveState.cs") {
        throw "Source\SaveStates\PanthSaveState.cs must be removed"
    }
    foreach ($file in $sourceFiles) {
        Assert-NotContains $file.FullName "PanthSaveState"
        Assert-NotContains $file.FullName "Pantheon"
    }

    Assert-Contains "Source\SaveStates\SaveStateManager.cs" 'Savestates 1.2.2.1'
    Assert-NotContains "Source\SaveStates\SaveStateManager.cs" 'Savestates 1.4.3.2'
    Assert-Contains "Source\SaveStates\SceneWatcher.cs" 'USceneManager.GetActiveScene().name'
    Assert-Contains "Source\EnemyData.cs" 'PlayMakerFSM FSM'
    Assert-Contains "Source\EnemiesPanel.cs" 'health_manager_enemy'
    Assert-Contains "Source\SaveStates\SaveState.cs" 'ChangeToScene(data.saveScene, "dreamGate", 0f)'
    foreach ($unsupportedText in @("SceneLoadInfo", "BeginSceneTransition", "IsInSceneTransition")) {
        Assert-NotContains "Source\SaveStates\SaveState.cs" $unsupportedText
    }
    Assert-NotContains "Source\SaveStates\SaveState.cs" 'cameraCtrl.PositionToHero('
    Assert-NotContains "Source\SaveStates\SaveState.cs" 'GameManager.instance.BeginScene();'
    Assert-Contains "Source\BindableFunctions\Cheats.cs" 'ReadyForRespawn();'

    $en = Get-Content -Raw -Encoding UTF8 -LiteralPath "Source\Languages\en.json" | ConvertFrom-Json -AsHashtable
    $zh = Get-Content -Raw -Encoding UTF8 -LiteralPath "Source\Languages\zh.json" | ConvertFrom-Json -AsHashtable
    $missingChinese = @($en.Keys | Where-Object { -not $zh.ContainsKey($_) })
    $missingEnglish = @($zh.Keys | Where-Object { -not $en.ContainsKey($_) })
    if ($missingChinese.Count -or $missingEnglish.Count) {
        throw "Language dictionaries have different keys"
    }

    Assert-Contains "README.md" 'Hollow Knight DebugMod Legacy 1.2.2.1'
    Assert-Contains "README.md" 'Settings 1.2.2.1.json'
    Assert-Contains "README.md" 'Savestates 1.2.2.1'
    Assert-NotContains "README.md" 'Hollow Knight DebugMod Legacy 1.4.3.2'

    if ($RequireArtifacts) {
        $archive = "Source\DebugMod-Legacy-1.2.2.1.zip"
        $binary = "Source\bin\Release\DebugMod.dll"
        $deployed = "D:\HK_ver\1221\hollow_knight_Data\Managed\Mods\DebugMod.dll"
        foreach ($path in @($archive, $binary, $deployed, "Source\bin\Release\DebugMod.pdb",
            "Source\bin\Release\DebugMod.xml", "Source\SHA.txt", "Source\VERSION.txt")) {
            Assert-File $path
        }

        Add-Type -AssemblyName System.IO.Compression.FileSystem
        $zip = [System.IO.Compression.ZipFile]::OpenRead((Resolve-Path -LiteralPath $archive))
        try {
            $expectedEntries = @("DebugMod.dll", "DebugMod.pdb", "DebugMod.xml", "README.md")
            $actualEntries = @($zip.Entries | ForEach-Object FullName | Sort-Object)
            if (($actualEntries -join "|") -ne (($expectedEntries | Sort-Object) -join "|")) {
                throw "Release ZIP has unexpected entries: $($actualEntries -join ', ')"
            }

            $readmeEntry = $zip.GetEntry("README.md")
            $reader = New-Object System.IO.StreamReader($readmeEntry.Open())
            try { $zipReadme = $reader.ReadToEnd() } finally { $reader.Dispose() }
            if ($zipReadme -notmatch 'Legacy 1\.2\.2\.1' -or $zipReadme -match 'Legacy 1\.4\.3\.2') {
                throw "Release ZIP contains an outdated README"
            }

            $dllEntry = $zip.GetEntry("DebugMod.dll")
            $sha = [System.Security.Cryptography.SHA256]::Create()
            try {
                $stream = $dllEntry.Open()
                try { $zipDllHash = ([BitConverter]::ToString($sha.ComputeHash($stream))).Replace("-", "") }
                finally { $stream.Dispose() }
            }
            finally { $sha.Dispose() }
        }
        finally { $zip.Dispose() }

        $binaryHash = (Get-FileHash -Algorithm SHA256 -LiteralPath $binary).Hash
        $deployedHash = (Get-FileHash -Algorithm SHA256 -LiteralPath $deployed).Hash
        if ($zipDllHash -ne $binaryHash -or $deployedHash -ne $binaryHash) {
            throw "Repository, deployed, and ZIP DLL hashes differ"
        }

        $archiveHash = (Get-FileHash -Algorithm SHA256 -LiteralPath $archive).Hash
        if ((Get-Content -Raw -LiteralPath "Source\SHA.txt") -notmatch [regex]::Escape($archiveHash)) {
            throw "SHA.txt does not match the release ZIP"
        }
        if ((Get-Content -Raw -LiteralPath "Source\VERSION.txt").Trim() -ne "1.4.10.5") {
            throw "VERSION.txt must contain 1.4.10.5"
        }
    }

    "Legacy 1.2.2.1 validation passed"
}
finally {
    Pop-Location
}
