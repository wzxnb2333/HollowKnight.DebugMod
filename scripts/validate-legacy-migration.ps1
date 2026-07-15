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
    $match = [regex]::Match($text,
        '(?i)(?:(?<![a-z0-9])[a-z]:(?:\\{1,2}|/(?!/))(?:[a-z0-9_. ()-]+(?:\\{1,2}|/)){1,}[a-z0-9_. ()*-]+|/(?:Users|home|private|tmp|var/folders|mnt/[a-z])/[a-z0-9_. ()/-]+)' )
    if ($match.Success) {
        throw "$Label contains a local absolute path: $($match.Value)"
    }
}

function Assert-NoLocalAbsolutePathInFile([string]$Path) {
    Assert-File $Path
    Assert-NoLocalAbsolutePath ([System.IO.File]::ReadAllBytes((Resolve-Path -LiteralPath $Path))) $Path
}

Push-Location -LiteralPath $root
try {
    $requiredFiles = @(
        "Source\DebugMod.cs",
        "Source\DebugExport\DebugExport.cs",
        "Source\DebugExport\TopMenuButtons.cs",
        "Source\Helpers\Localization.cs",
        "Source\InfoPanels\TogglableInfoPanel.cs",
        "Source\InfoPanels\CustomInfoPanel.cs",
        "Source\InfoPanels\SimpleInfoPanel.cs",
        "Source\InfoPanels\BottomRightInfoPanel.cs",
        "Source\Languages\en.json",
        "Source\Languages\zh.json",
        "Source\UI\Canvas\CanvasNode.cs",
        "Source\UI\MainPanel.cs",
        "Source\UI\SaveStatesPanel.cs",
        "Source\UI\EnemiesPanelView.cs",
        "Source\UI\ConsolePanel.cs",
        "Source\UI\InfoPanelView.cs"
    )
    foreach ($path in $requiredFiles) { Assert-File $path }

    [xml]$project = Get-Content -Raw -LiteralPath "Source\DebugMod.csproj"
    $targetFrameworks = @($project.Project.PropertyGroup.TargetFramework | Where-Object { $_ })
    if ($targetFrameworks -notcontains "net472") { throw "DebugMod.csproj must target net472" }

    $assemblyVersions = @($project.Project.PropertyGroup.AssemblyVersion | Where-Object { $_ })
    if ($assemblyVersions -notcontains "1.4.10.5") { throw "AssemblyVersion must remain 1.4.10.5" }

    $references = @($project.Project.ItemGroup.Reference.Include) -join "`n"
    if ($references -notmatch "MMHOOK_Assembly-CSharp") { throw "MMHOOK_Assembly-CSharp reference is missing" }

    $resources = @($project.Project.ItemGroup.EmbeddedResource.Include) -join ";"
    if ($resources -notmatch [regex]::Escape("Images\**\*.png") -or
        $resources -notmatch [regex]::Escape("Languages\**\*.json")) {
        throw "Images and Languages must be embedded resources"
    }

    Assert-Contains "Source\DebugMod.csproj" "DebugMod-Legacy-1.5.78.zip"
    Assert-Contains "Source\DebugMod.csproj" '$(OutputDirectory)\$(TargetName)'
    Assert-Contains "Source\DebugMod.csproj" '<PathMap>$(MSBuildProjectDirectory)=/src/DebugMod</PathMap>'
    Assert-Contains "Source\DebugMod.csproj" '<EnableSourceLink>false</EnableSourceLink>'
    Assert-Contains "Source\DebugMod.csproj" 'SourceFiles="$(TargetPath);$(TargetDir)$(TargetName).pdb;$(TargetDir)$(TargetName).xml'
    Assert-Contains ".gitignore" "LocalBuildProperties.props"
    Assert-Contains ".gitignore" "Source/*.zip"

    $unsupportedLibraries = @("BepInEx", "HarmonyX", "HarmonyLib", "TeamCherry.Localization")
    $projectAndSource = @(Get-Item -LiteralPath "Source\DebugMod.csproj") +
        @(Get-ChildItem -Recurse -File -LiteralPath "Source" -Filter "*.cs")
    foreach ($file in $projectAndSource) {
        foreach ($name in $unsupportedLibraries) { Assert-NotContains $file.FullName $name }
    }

    foreach ($file in Get-ChildItem -Recurse -File -LiteralPath "Source" -Filter "*.cs") {
        Assert-NotContains $file.FullName "GetValueOrDefault("
        Assert-NotContains $file.FullName "Array.Fill("
        Assert-NotContains $file.FullName "record struct"
    }

    Assert-Contains "Source\DebugMod.cs" "public class DebugMod : Mod"
    Assert-Contains "Source\DebugMod.cs" "IGlobalSettings<GlobalSettings>"
    Assert-Contains "Source\DebugMod.cs" "ILocalSettings<SaveSettings>"
    Assert-Contains "Source\DebugMod.cs" "ICustomMenuMod"
    Assert-Contains "Source\DebugMod.cs" "legacy-1.5.78"
    Assert-Contains "Source\DebugMod.cs" "GetPreloadNames()"
    Assert-Contains "Source\DebugMod.cs" "AddTopMenuContent"
    Assert-Contains "Source\DebugMod.cs" "if (added) GUIController.RequestMenuRebuild();"
    Assert-Contains "Source\DebugMod.cs" "AdditionalBindMethods.Add(name, (category, allowLock, method));"
    Assert-Contains "Source\InfoPanel.cs" "public abstract class InfoPanel"
    Assert-Contains "Source\InfoPanel.cs" "public static void AddInfoPanel(string Name, TogglableInfoPanel p)"
    Assert-Contains "Source\InfoPanel.cs" "ShowSprite = ShowSprite"
    Assert-Contains "Source\InfoPanel.cs" "BuiltLegacyPanels.Contains(legacyPanel)"
    Assert-Contains "Source\InfoPanel.cs" "legacyPanel.BuildPanel(LegacyCanvas)"
    Assert-NotContains "Source\InfoPanel.cs" "legacyPanel.BuildPanel(canvas)"
    Assert-Contains "Source\InfoPanels\CustomInfoPanel.cs" "public class CustomInfoPanel : TogglableInfoPanel"
    Assert-Contains "Source\UI\InfoPanelView.cs" "definition.ShowSprite"
    Assert-Contains "Source\UI\InfoPanelView.cs" "int index = 0;"
    Assert-Contains "Source\DebugExport\DebugExport.cs" "[ModExportName(nameof(DebugMod))]"
    Assert-Contains "Source\DebugExport\TopMenuButtons.cs" "class TextButton"
    Assert-Contains "Source\DebugExport\TopMenuButtons.cs" "class ImageButton"

    Assert-Contains "Source\Settings.cs" "UiLanguage"
    Assert-Contains "Source\Settings.cs" "MainPanelCurrentTab"
    Assert-Contains "Source\Settings.cs" "SaveStatePanelExpanded"
    Assert-Contains "Source\Settings.cs" "AllUiSuppressed"
    Assert-Contains "Source\Helpers\Localization.cs" "global::Language.Language.CurrentLanguage()"
    Assert-Contains "Source\UI\MainPanel.cs" 'public const string GameplayTab = "Gameplay";'
    Assert-Contains "Source\UI\MainPanel.cs" 'public const string ItemsTab = "Items";'
    Assert-Contains "Source\UI\MainPanel.cs" 'public const string KeybindsTab = "Keybinds";'
    Assert-Contains "Source\UI\SaveStatesPanel.cs" "SAVESTATE_FILE_READ"
    Assert-Contains "Source\UI\SaveStatesPanel.cs" "SAVESTATE_FILE_WRITE"
    Assert-Contains "Source\UI\SaveStatesPanel.cs" "SaveStateManager.GetSaveStatesInfo().ContainsKey(slot)"

    Assert-Contains "Source\GUIController.cs" "uiCanvas.pixelPerfect = true;"
    Assert-Contains "Source\GUIController.cs" "Cursor.visible = true;"
    Assert-Contains "Source\GUIController.cs" "bool hidePanels = hideCanvas || AllUiSuppressed;"
    Assert-Contains "Source\GUIController.cs" "bool visiblePanelNeedsMouse = !AllUiSuppressed"
    Assert-Contains "Source\GUIController.cs" "int requestedHitboxState = DebugMod.settings.ShowHitBoxes;"
    Assert-NotContains "Source\GUIController.cs" "int requestedHitboxState = AllUiSuppressed ? 0 : DebugMod.settings.ShowHitBoxes;"
    Assert-Contains "Source\BindableFunctions\Panels.cs" "bool suppressed = !GUIController.AllUiSuppressed;"
    Assert-NotContains "Source\BindableFunctions\Panels.cs" "DebugMod.settings.InfoPanelVisible = active;"
    Assert-NotContains "Source\EnemiesPanel.cs" "overlaysSuppressed"
    Assert-Contains "Source\EnemiesPanel.cs" "!GUIController.HidePanels()"
    Assert-Contains "Source\Console.cs" "!GUIController.HidePanels()"
    Assert-Contains "Source\InfoPanel.cs" "!GUIController.HidePanels()"
    Assert-Contains "Source\BindableFunctions\Visual.cs" "On.InputHandler.SetCursorVisible -= CursorDisplayActive;"
    Assert-Contains "Source\BindableFunctions\Visual.cs" "orig(self, true);"
    Assert-NotContains "Source\BindableFunctions\Visual.cs" "On.InputHandler.OnGUI"
    Assert-Contains "Source\GUIController.cs" "DebugMod.PauseGameNoUIActive"
    Assert-Contains "Source\GUIController.cs" "BindableFunctions.SetAlwaysShowCursor();"
    Assert-Contains "Source\BindableFunctions\Visual.cs" "ModHooks.CursorHook"
    Assert-Contains "Source\Hitbox\HitboxViewer.cs" "ModHooks.ColliderCreateHook"

    Assert-Contains "Source\SaveStates\SaveStateManager.cs" "ReadFileSlotToQuickState"
    Assert-Contains "Source\SaveStates\SaveStateManager.cs" "WriteQuickStateToFile"
    Assert-Contains "Source\SaveStates\SaveStateManager.cs" 'Directory.GetFiles(path, "savestate*.json")'
    $saveManager = Get-Content -Raw -LiteralPath "Source\SaveStates\SaveStateManager.cs"
    if ($saveManager -notmatch 'quickState\.data = state\.DeepCopy\(\);\s*quickState\.LoadTempState\(\);') {
        throw "Reading a file slot must update and immediately load the quickslot"
    }

    $en = Get-Content -Raw -Encoding UTF8 -LiteralPath "Source\Languages\en.json" | ConvertFrom-Json -AsHashtable
    $zh = Get-Content -Raw -Encoding UTF8 -LiteralPath "Source\Languages\zh.json" | ConvertFrom-Json -AsHashtable
    $missingChinese = @($en.Keys | Where-Object { -not $zh.ContainsKey($_) })
    $missingEnglish = @($zh.Keys | Where-Object { -not $en.ContainsKey($_) })
    if ($missingChinese.Count -or $missingEnglish.Count) {
        throw "Language dictionaries have different keys"
    }

    foreach ($text in @(
        "1.5.78.11833", "2020.2.2f1", "Modding API", "DebugMod-Legacy-1.5.78.zip",
        "ModLog.txt", "Player.log", "DebugMod.GlobalSettings.json", "Savestates Current Patch",
        "bc9f0db3d0916b05cd5a2420bb602fb1b239ce3ff6c289fd84bffb682fb8f1d6",
        "hollow_knight.exe", "卸载与恢复", "Uninstall and restore", "<BACKUP_DIR>"
    )) { Assert-Contains "README.md" $text }

    if ($RequireArtifacts) {
        $archivePath = "Source\DebugMod-Legacy-1.5.78.zip"
        $pdbPath = "Source\bin\Release\DebugMod.pdb"
        foreach ($path in @($archivePath, $pdbPath, "Source\SHA.txt", "Source\VERSION.txt")) { Assert-File $path }
        Assert-NoLocalAbsolutePathInFile $pdbPath

        $archive = [System.IO.Compression.ZipFile]::OpenRead((Resolve-Path -LiteralPath $archivePath))
        try {
            $actualEntries = @($archive.Entries.Name | Sort-Object)
            $expectedEntries = @("DebugMod.dll", "DebugMod.pdb", "DebugMod.xml", "README.md") | Sort-Object
            if (Compare-Object $expectedEntries $actualEntries) { throw "Legacy ZIP has unexpected contents" }

            foreach ($entry in $archive.Entries) {
                $stream = $entry.Open()
                $memory = [System.IO.MemoryStream]::new()
                try {
                    $stream.CopyTo($memory)
                    Assert-NoLocalAbsolutePath $memory.ToArray() "$archivePath::$($entry.FullName)"
                }
                finally {
                    $memory.Dispose()
                    $stream.Dispose()
                }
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

        [xml]$localBuild = Get-Content -Raw -LiteralPath "Source\LocalBuildProperties.props"
        $outputDirectory = [string]$localBuild.Project.PropertyGroup.OutputDirectory
        foreach ($name in @("DebugMod.dll", "DebugMod.pdb", "DebugMod.xml")) {
            Assert-File (Join-Path $outputDirectory "DebugMod\$name")
        }
    }

    "Legacy migration validation passed"
}
finally {
    Pop-Location
}
