$ErrorActionPreference = 'Stop'
$root = (Resolve-Path "$PSScriptRoot\..\..").Path
$simBin = Join-Path $root 'src\Sim\bin\Release\netstandard2.1'
$pluginDir = Join-Path $root 'unity\Assets\Plugins\GS'
$streamDir = Join-Path $root 'unity\Assets\StreamingAssets'

New-Item -ItemType Directory -Force -Path $pluginDir | Out-Null
Get-ChildItem -Path $simBin -Filter 'GS.*.dll' | ForEach-Object {
    Copy-Item $_.FullName -Destination $pluginDir -Force
}
Copy-Item (Join-Path $root 'src\Land\bin\Release\netstandard2.1\GS.Land.dll') -Destination $pluginDir -Force
Copy-Item (Join-Path $root 'src\Shapes\bin\Release\netstandard2.1\GS.Shapes.dll') -Destination $pluginDir -Force

$scenarios = @{ 'data_world2000' = 'data\world2000'; 'data_world2000_subset' = 'data\world2000_subset' }
foreach ($scenario in $scenarios.Keys) {
    $src = Join-Path $root $scenarios[$scenario]
    $dst = Join-Path $streamDir $scenario
    if (Test-Path $src) {
        New-Item -ItemType Directory -Force -Path $dst | Out-Null
        Copy-Item -Path "$src\*.json" -Destination $dst -Force
    }
}

$evSrc = Join-Path $root 'art\events_sample'
$evDst = Join-Path $streamDir 'events'
New-Item -ItemType Directory -Force -Path $evDst | Out-Null
$copiedClips = 0
Get-ChildItem -Path $evSrc -Filter '*.mp4' | ForEach-Object {
    Copy-Item $_.FullName -Destination $evDst -Force
    $copiedClips++
}

Write-Host "Synced $((Get-ChildItem $pluginDir -Filter 'GS.*.dll').Count) GS DLLs, scenarios, and ALL $copiedClips event animation clips."
