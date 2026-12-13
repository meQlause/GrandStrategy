param(
    [Parameter(Mandatory)][ValidateSet('land','air','sea','rail','road','energy_port')][string]$Category,
    [Parameter(Mandatory)][ValidateSet('movie','check')][string]$Mode
)
$ErrorActionPreference = 'Stop'
if ($PSScriptRoot -ne 'C:\Users\ardial\gs_unitkit\astra') { throw 'Khusus laptop render' }
Set-Location $PSScriptRoot
$free = (Get-CimInstance Win32_OperatingSystem).FreePhysicalMemory
$video = [int](& nvidia-smi --query-gpu=memory.free --format=csv,noheader,nounits)
Write-Output "RAM KiB $free VRAM MiB $video"
if ($free -lt 2621440 -or $video -lt 2100) { throw 'RAM' }
$busy = Get-CimInstance Win32_Process -Filter "Name='blender.exe'" | Where-Object {
    $_.CommandLine -like '*gs_unitkit*astra*uk_*.py*'
}
if ($busy) { throw 'Busy' }
$blender = 'C:/Program Files/Blender Foundation/Blender 5.2/blender.exe'
$log = "anim_$Category.log"
& $blender -b --factory-startup -t 4 --python-exit-code 1 -P "$PSScriptRoot\uk_anim_render.py" -- $Category $Mode > $log
$status = $LASTEXITCODE
Get-Content $log -Tail 16
exit $status
