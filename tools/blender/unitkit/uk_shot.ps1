param([string]$Dir = "C:/Users/ardial/gs_unitkit/work/sheets")
$free = (Get-CimInstance Win32_OperatingSystem).FreePhysicalMemory / 1MB
Write-Output ("free GB before: {0:N2}" -f $free)
if ($free -lt 1.5) { Write-Output "NOT ENOUGH RAM"; exit 2 }
$edge = "C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe"
$jobs = @{ "style_sheet" = "1760,4600"; "turntable" = "1740,1500"; "lods" = "1780,1200"; "teams" = "1780,800"; "context" = "2360,1000" }
foreach ($k in $jobs.Keys) {
  $size = $jobs[$k]
  $p = Start-Process -FilePath $edge -ArgumentList @("--headless=new", "--disable-gpu", "--hide-scrollbars", "--force-device-scale-factor=1", "--allow-file-access-from-files", "--window-size=$size", "--screenshot=$Dir/$k.png", "file:///$Dir/$k.html") -PassThru -Wait
  Write-Output "$k done"
}
Get-Process msedge -ErrorAction SilentlyContinue | Stop-Process -Force
