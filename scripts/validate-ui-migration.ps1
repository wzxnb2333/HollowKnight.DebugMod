$ErrorActionPreference = "Stop"

function Assert-Contains([string]$Path, [string]$Text) {
    if (-not (Select-String -LiteralPath $Path -SimpleMatch $Text -Quiet)) {
        throw "$Path is missing: $Text"
    }
}

function Assert-NotContains([string]$Path, [string]$Text) {
    if (Select-String -LiteralPath $Path -SimpleMatch $Text -Quiet) {
        throw "$Path still contains: $Text"
    }
}

Assert-Contains "Source\UI\Canvas\CanvasText.cs" "t.verticalOverflow = VerticalWrapMode.Overflow;"
Assert-Contains "Source\UI\SaveStatesPanel.cs" "public sealed class SaveStatesPanel"
Assert-Contains "Source\UI\MainPanel.cs" "AppendActionGrid"
Assert-NotContains "Source\UI\MainPanel.cs" "SavestatesTab"
Assert-Contains "Source\ModHooks.cs" '[HarmonyPatch(typeof(InputHandler), "SetCursorVisible")]'
Assert-Contains "Source\UI\UICommon.cs" "LeftSideWidth => Mathf.Clamp(ScaleWidth(600), 420, 600);"
Assert-Contains "Source\UI\InfoPanelView.cs" "private static float FullWidth => UICommon.LeftSideWidth;"
Assert-Contains "Source\UI\InfoPanelView.cs" "float columnWidth = (FullWidth - margin * 2f) / 2f;"
Assert-NotContains "Source\UI\InfoPanelView.cs" "Append(panel, 2,"
Assert-NotContains "Source\UI\InfoPanelView.cs" "UICommon.AddBackground(this);"
Assert-NotContains "Source\UI\ConsolePanel.cs" "UICommon.AddBackground(this);"
Assert-Contains "Source\GUIController.cs" "uiCanvas.pixelPerfect = true;"
Assert-Contains "Source\GUIController.cs" "int requestedHitboxState = DebugMod.settings.ShowHitBoxes;"
Assert-NotContains "Source\GUIController.cs" "int requestedHitboxState = AllUiSuppressed ? 0 : DebugMod.settings.ShowHitBoxes;"
Assert-Contains "Source\UI\SaveStatesPanel.cs" "SAVESTATE_FILE_READ"
Assert-Contains "Source\UI\SaveStatesPanel.cs" "SAVESTATE_FILE_WRITE"
Assert-NotContains "Source\UI\SaveStatesPanel.cs" "SAVESTATE_SELECT_SLOT_BUTTON"
Assert-Contains "Source\SaveStates\SaveStateManager.cs" "ReadFileSlotToQuickState"
Assert-Contains "Source\SaveStates\SaveStateManager.cs" "WriteQuickStateToFile"
Assert-Contains "Source\SaveStates\SaveStateManager.cs" 'Directory.GetFiles(path, "savestate*.json")'
Assert-Contains "Source\SaveStates\SaveStateManager.cs" "int.TryParse"
Assert-Contains "Source\Hitbox\HitboxViewer.cs" "Object.Destroy(hitboxRender.gameObject);"
Assert-Contains "Source\GUIController.cs" "hitboxes.Unload();"
Assert-Contains "Source\DebugMod.csproj" "<IncludeSourceRevisionInInformationalVersion>false</IncludeSourceRevisionInInformationalVersion>"
Assert-Contains "Source\DebugMod.csproj" "<EnableSourceLink>false</EnableSourceLink>"
Assert-Contains "Source\DebugMod.csproj" "<EmbedUntrackedSources>false</EmbedUntrackedSources>"

$infoSource = Get-Content -Raw -LiteralPath "Source\UI\InfoPanelView.cs"
$fullPanel = [regex]::Match($infoSource,
    "(?s)private static void BuildFullPanel.*?private static void BuildMinimalPanel").Value
$infoEntries = [regex]::Matches($fullPanel, 'Append\(panel,\s*(\d),.*?"(INFOPANEL_[A-Z]+)"')
$columns = @($infoEntries | ForEach-Object { [int]$_.Groups[1].Value })
$keys = @($infoEntries | ForEach-Object { $_.Groups[2].Value })
if ($infoEntries.Count -ne 54 -or
    @($columns | Where-Object { $_ -eq 0 }).Count -ne 27 -or
    @($columns | Where-Object { $_ -eq 1 }).Count -ne 27 -or
    @($keys | Sort-Object -Unique).Count -ne 54) {
    throw "Full info panel must contain 54 unique entries split 27/27 across two columns"
}

$savePanelSource = Get-Content -Raw -LiteralPath "Source\UI\SaveStatesPanel.cs"
if ($savePanelSource -match '(?s)AppendActionGrid\(builder,\s*\(\"Quickslot save to file\"') {
    throw "Savestate file slots must use per-row Read/Write buttons instead of four operation buttons"
}

$saveManagerSource = Get-Content -Raw -LiteralPath "Source\SaveStates\SaveStateManager.cs"
$directRead = [regex]::Match($saveManagerSource,
    '(?s)ReadFileSlotToQuickState\(int slot\).*?WriteQuickStateToFile').Value
if ($directRead -notmatch 'quickState\.data = state\.DeepCopy\(\);\s*quickState\.LoadTempState\(\);') {
    throw "Reading a file slot must update and immediately load the quickslot"
}

$managerConstructor = [regex]::Match($saveManagerSource,
    '(?s)internal SaveStateManager\(\).*?#region saving').Value
if ([regex]::Matches($managerConstructor, 'RefreshStateMenu\(\)').Count -ne 1) {
    throw "SaveStateManager must refresh the initial page exactly once"
}

$en = Get-Content -Raw -Encoding UTF8 -LiteralPath "Source\Languages\en.json" | ConvertFrom-Json -AsHashtable
$zh = Get-Content -Raw -Encoding UTF8 -LiteralPath "Source\Languages\zh.json" | ConvertFrom-Json -AsHashtable
if (@($en.Keys | Where-Object { -not $zh.ContainsKey($_) }).Count -ne 0 -or
    @($zh.Keys | Where-Object { -not $en.ContainsKey($_) }).Count -ne 0) {
    throw "Language dictionaries have different keys"
}

"UI migration validation passed"
