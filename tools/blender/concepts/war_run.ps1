param([string]$Mode = "anim", [string]$Frames = "", [int]$Step = 1, [double]$Scale = 1.0, [string]$Out = "C:/Users/ardial/gs_concepts/war_out")
$root = "C:/Users/ardial/gs_concepts"
$free = (Get-CimInstance Win32_OperatingSystem).FreePhysicalMemory / 1MB
Write-Output ("free GB before: {0:N2}" -f $free)
if ($free -lt 1.5) { Write-Output "NOT ENOUGH RAM"; exit 2 }
$blender = "C:/Program Files/Blender Foundation/Blender 5.2/blender.exe"
$log = "$Out/log_$Mode.txt"
New-Item -ItemType Directory -Force $Out | Out-Null
$argsList = @("-b", "--factory-startup", "-P", "$root/scripts/war_render.py", "--", "--kit", "$root/kit/map_concepts_kit", "--out", $Out, "--mode", $Mode, "--step", "$Step", "--scale", "$Scale")
if ($Frames -ne "") { $argsList += @("--frames", $Frames) }
& $blender @argsList 2>&1 | Out-File -Encoding utf8 $log
Get-Content $log | Select-String -Pattern "\[war\]|Error|error|Traceback|line \d+|Exception" | Select-Object -Last 60 | ForEach-Object { $_.Line }
Get-Process blender -ErrorAction SilentlyContinue | Stop-Process -Force
Write-Output ("free GB after: {0:N2}" -f ((Get-CimInstance Win32_OperatingSystem).FreePhysicalMemory / 1MB))
