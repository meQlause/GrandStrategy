param(
    [Parameter(Mandatory)][ValidateSet('land','air','sea','structure','civil','sample','hub','energy','industry','rural','city','nature','network')][string]$Category,
    [Parameter(Mandatory)][ValidateSet('check','make','preview','crop','export','verify')][string]$Mode,
    [Parameter(ValueFromRemainingArguments)][string[]]$Names
)
$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
if ($env:COMPUTERNAME -eq '' -or $PSScriptRoot -notlike 'C:\Users\ardial\gs_unitkit\astra*') {
    throw 'Khusus laptop render'
}
$memory = (Get-CimInstance Win32_OperatingSystem).FreePhysicalMemory
$freeVideo = [int](& nvidia-smi --query-gpu=memory.free --format=csv,noheader,nounits)
Write-Output "RAM KiB $memory VRAM MiB $freeVideo"
$headroom = if ($Category -eq 'sea' -and $Mode -eq 'make') { 2621440 } else { 1572864 }
if ($memory -lt (524288 + $headroom) -or $freeVideo -lt 2100) { throw 'RAM' }
$workers = @(Get-CimInstance Win32_Process -Filter "Name='blender.exe'" | Where-Object {
    $_.CommandLine -like '*gs_unitkit*astra*uk_batch*.py*'
})
if ($workers.Count) { throw 'Busy' }
$script = 'uk_batch.py'
$options = @($Category,$Mode) + $Names
if ($Mode -eq 'verify') {
    $script = 'uk_batch_verify.py'
    $options = @($Category)
}
$blender = 'C:/Program Files/Blender Foundation/Blender 5.2/blender.exe'
& $blender -b --factory-startup -t 4 --python-exit-code 1 -P "$PSScriptRoot\$script" -- @options > job.log
$status = $LASTEXITCODE
if ($Mode -eq 'verify') {
    Select-String -Path job.log -Pattern 'BASE|PASS|GEAR'
}
Get-Content job.log -Tail 20
Get-Process blender,msedge -ErrorAction SilentlyContinue
exit $status
