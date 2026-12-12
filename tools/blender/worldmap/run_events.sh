#!/bin/sh
K="-i $HOME/.ssh/render_laptop -o BatchMode=yes -o ConnectTimeout=10"
H=ardial@192.168.1.4
R="D:/game/GrandStrategy"
W=/d/game/GrandStrategy
EVENT="$1"; SCALE="${2:-1.0}"; MODE="${3:-all}"
OUT="$R/art/events_sample"
ssh -T $K $H "powershell -NoProfile -Command \"New-Item -ItemType Directory -Force '$R/tools/blender/worldmap','$R/art/source/dem','$OUT' | Out-Null; \$f=(Get-CimInstance Win32_OperatingSystem).FreePhysicalMemory/1MB; Write-Output ('free GB '+[math]::Round(\$f,1)); if(\$f -lt 1.5){exit 9}\"" || exit 1
ssh -T $K $H "powershell -NoProfile -Command \"& 'C:/Program Files/Blender Foundation/Blender 5.2/blender.exe' -b --factory-startup -P '$R/tools/blender/worldmap/events.py' -- --config $R/tools/blender/worldmap/worldmap.json --dem $R/art/source/dem/etopo180_java_bali.csv --event $EVENT --out $OUT --scale $SCALE --mode $MODE 2>&1 | Select-Object -Last 30\""
mkdir -p $W/art/events_sample
scp -q $K "$H:$OUT/$EVENT*" $W/art/events_sample/
