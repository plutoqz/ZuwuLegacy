param(
    [string]$RepoRoot = (Resolve-Path (Join-Path $PSScriptRoot "..\..")).Path,
    [string]$TmlRoot = "E:\SteamLibrary\steamapps\common\tModLoader",
    [int]$Port = 7791,
    [int]$TimeoutSeconds = 240
)

$ErrorActionPreference = "Stop"

$testRoot = Join-Path $RepoRoot ".tml-test"
$testMods = Join-Path $testRoot "Mods"
$testWorlds = Join-Path $testRoot "Worlds"
$userMods = Join-Path ([Environment]::GetFolderPath("MyDocuments")) "My Games\Terraria\tModLoader\Mods"
$dotnet = Join-Path $TmlRoot "dotnet\dotnet.exe"
$serverLog = Join-Path $TmlRoot "tModLoader-Logs\server.log"

New-Item -ItemType Directory -Force -Path $testMods, $testWorlds | Out-Null

Push-Location $TmlRoot
try {
    & $dotnet "tModLoader.dll" -build $RepoRoot -nosteam
    if ($LASTEXITCODE -ne 0) {
        throw "tModLoader build failed with exit code $LASTEXITCODE."
    }
}
finally {
    Pop-Location
}

$ZuwuLegacy = Join-Path $userMods "ZuwuLegacy.tmod"
$structureHelper = Join-Path $userMods "StructureHelper.tmod"
if (!(Test-Path $ZuwuLegacy)) {
    throw "ZuwuLegacy.tmod was not found at $ZuwuLegacy."
}
if (!(Test-Path $structureHelper)) {
    throw "StructureHelper.tmod was not found at $structureHelper. Run tools\structurehelper\install_structurehelper.ps1 first."
}

Copy-Item -Force -Path $ZuwuLegacy -Destination (Join-Path $testMods "ZuwuLegacy.tmod")
Copy-Item -Force -Path $structureHelper -Destination (Join-Path $testMods "StructureHelper.tmod")

ConvertTo-Json -InputObject ([string[]]@("ZuwuLegacy", "StructureHelper")) |
    Set-Content -Path (Join-Path $testMods "enabled.json") -Encoding UTF8

$stamp = Get-Date -Format "yyyyMMddHHmmss"
$world = Join-Path $testWorlds "worldgen_structurehelper_$stamp.wld"
$config = Join-Path $testRoot "serverconfig_structurehelper_$stamp.txt"

@"
world=$world
autocreate=3
worldname=worldgen_structurehelper_$stamp
seed=ZuwuLegacyStructureHelper$stamp
difficulty=1
maxplayers=1
port=$Port
password=
language=zh-Hans
upnp=0
"@ | Set-Content -Path $config -Encoding UTF8

$args = @(
    "tModLoader.dll",
    "-server",
    "-nosteam",
    "-tmlsavedirectory",
    $testRoot,
    "-config",
    $config
)

$proc = Start-Process -FilePath $dotnet -ArgumentList $args -WorkingDirectory $TmlRoot -WindowStyle Hidden -PassThru
$deadline = (Get-Date).AddSeconds($TimeoutSeconds)
$matchedValidation = $false

try {
    while ((Get-Date) -lt $deadline) {
        Start-Sleep -Seconds 2

        if ($proc.HasExited) {
            break
        }

        if (Test-Path $serverLog) {
            $content = Get-Content -Path $serverLog -Raw -ErrorAction SilentlyContinue
            if ($content -match "Tang Relic validation:") {
                $matchedValidation = $true
                break
            }
        }
    }
}
finally {
    if (!$proc.HasExited) {
        Stop-Process -Id $proc.Id -Force
        Wait-Process -Id $proc.Id -Timeout 10 -ErrorAction SilentlyContinue
    }
}

if (!(Test-Path $serverLog)) {
    throw "server.log was not created."
}

$interestingLines = Get-Content -Path $serverLog |
    Select-String -Pattern "StructureHelper|ZuwuLegacy|Tang Relic|Exception|error|fail" -CaseSensitive:$false |
    Select-Object -Last 80

if (!$matchedValidation) {
    $interestingLines | ForEach-Object { $_.Line }
    throw "Tang Relic validation line was not found before timeout."
}

[PSCustomObject]@{
    MatchedValidation = $matchedValidation
    Config = $config
    World = $world
    ServerLog = $serverLog
}

$interestingLines | ForEach-Object { $_.Line }
