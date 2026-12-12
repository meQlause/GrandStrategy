param([string]$Out = "C:/Users/ardial/gs_concepts/war_out")
$ff = "C:/Users/ardial/gs_concepts/ffmpeg.exe"
$free = (Get-CimInstance Win32_OperatingSystem).FreePhysicalMemory / 1MB
Write-Output ("free GB before: {0:N2}" -f $free)
if ($free -lt 1.5) { Write-Output "NOT ENOUGH RAM"; exit 2 }
$in = "$Out/frames/f_%04d.png"
& $ff -y -loglevel error -framerate 24 -i $in -c:v libx264 -pix_fmt yuv420p -crf 18 -preset slow -movflags +faststart "$Out/war_concept_1080p.mp4"
& $ff -y -loglevel error -framerate 24 -i $in -vf "fps=15,scale=854:-1:flags=lanczos" -c:v libwebp -quality 70 -compression_level 6 -loop 0 "$Out/war_concept_loop.webp"
& $ff -y -loglevel error -framerate 24 -i $in -vf "fps=12,scale=640:-1:flags=lanczos,split[a][b];[a]palettegen=max_colors=160:stats_mode=diff[p];[b][p]paletteuse=dither=bayer:bayer_scale=4:diff_mode=rectangle" -loop 0 "$Out/war_concept_loop.gif"
Get-ChildItem $Out -File | Select-Object Name, @{n = "MB"; e = { [math]::Round($_.Length / 1MB, 2) } } | Format-Table -AutoSize | Out-String
Get-Process ffmpeg -ErrorAction SilentlyContinue | Stop-Process -Force
