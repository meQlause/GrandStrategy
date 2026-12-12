param([string]$Script, [string]$Rest = "")
$root = "C:/Users/ardial/gs_unitkit"
$free = (Get-CimInstance Win32_OperatingSystem).FreePhysicalMemory / 1MB
Write-Output ("free GB before: {0:N2}" -f $free)
if ($free -lt 1.5) { Write-Output "NOT ENOUGH RAM"; exit 2 }
$blender = "C:/Program Files/Blender Foundation/Blender 5.2/blender.exe"
$log = "$root/log_$Script.txt"
$argsList = @("-b", "--factory-startup", "-P", "$root/scripts/$Script.py", "--") + ($Rest -split ",")
& $blender @argsList 2>&1 | Out-File -Encoding utf8 $log
Get-Content $log | Select-String -Pattern "\[uk\]|\[war\]|Error|error|Traceback|line \d+|Exception" | Select-Object -Last 50 | ForEach-Object { $_.Line }
Get-Process blender -ErrorAction SilentlyContinue | Stop-Process -Force
Write-Output ("free GB after: {0:N2}" -f ((Get-CimInstance Win32_OperatingSystem).FreePhysicalMemory / 1MB))
