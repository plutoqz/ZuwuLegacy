param(
    [string]$Version = "3.1.1",
    [string]$ExpectedSha256 = "29ae998124f3bb7ba4d064f74b8bd48962864f211f701b83dcd55ee23c0aa078",
    [string]$RepoRoot = (Resolve-Path (Join-Path $PSScriptRoot "..\..")).Path,
    [string]$UserModsDir = (Join-Path ([Environment]::GetFolderPath("MyDocuments")) "My Games\Terraria\tModLoader\Mods")
)

$ErrorActionPreference = "Stop"

$downloadDir = Join-Path $env:TEMP "structurehelper-install"
$downloadPath = Join-Path $downloadDir "StructureHelper-$Version.tmod"
$testModsDir = Join-Path $RepoRoot ".tml-test\Mods"
$url = "https://github.com/ScalarVector1/StructureHelper/releases/download/$Version/StructureHelper.tmod"

New-Item -ItemType Directory -Force -Path $downloadDir, $UserModsDir, $testModsDir | Out-Null

Invoke-WebRequest -Uri $url -OutFile $downloadPath

$actualSha256 = (Get-FileHash -Algorithm SHA256 -Path $downloadPath).Hash.ToLowerInvariant()
if ($actualSha256 -ne $ExpectedSha256.ToLowerInvariant()) {
    throw "StructureHelper.tmod SHA256 mismatch. Expected $ExpectedSha256, got $actualSha256."
}

Copy-Item -Force -Path $downloadPath -Destination (Join-Path $UserModsDir "StructureHelper.tmod")
Copy-Item -Force -Path $downloadPath -Destination (Join-Path $testModsDir "StructureHelper.tmod")

$userEnabled = Join-Path $UserModsDir "enabled.json"
$testEnabled = Join-Path $testModsDir "enabled.json"

function Expand-EnabledModName([object]$Item) {
    if ($null -eq $Item) {
        return
    }

    if ($Item -is [string]) {
        Write-Output $Item
        return
    }

    if ($Item -is [System.Collections.IEnumerable]) {
        foreach ($child in $Item) {
            Expand-EnabledModName $child
        }

        return
    }

    $valueProp = $Item.PSObject.Properties["value"]
    if ($null -ne $valueProp) {
        foreach ($child in @($valueProp.Value)) {
            Expand-EnabledModName $child
        }
    }
}

if (Test-Path $userEnabled) {
    $rawEnabled = Get-Content -Path $userEnabled -Raw
    $enabledMods = if (![string]::IsNullOrWhiteSpace($rawEnabled)) {
        @(Expand-EnabledModName ($rawEnabled | ConvertFrom-Json))
    }
    else {
        @()
    }
}
else {
    $enabledMods = @()
}

$enabledMods = @($enabledMods + "StructureHelper" | Where-Object { ![string]::IsNullOrWhiteSpace($_) } | Select-Object -Unique)
ConvertTo-Json -InputObject ([string[]]$enabledMods) | Set-Content -Path $userEnabled -Encoding UTF8

ConvertTo-Json -InputObject ([string[]]@("ZuwuLegacy", "StructureHelper")) | Set-Content -Path $testEnabled -Encoding UTF8

[PSCustomObject]@{
    Version = $Version
    Sha256 = $actualSha256
    UserInstall = Join-Path $UserModsDir "StructureHelper.tmod"
    TestInstall = Join-Path $testModsDir "StructureHelper.tmod"
    UserEnabled = $userEnabled
    TestEnabled = $testEnabled
}
