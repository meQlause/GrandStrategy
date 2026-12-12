#!/bin/sh
set -e
K="-i $HOME/.ssh/render_laptop -o BatchMode=yes -o ConnectTimeout=10"
H=ardial@DESKTOP-1RFBDIK
R="D:/game/GrandStrategy"
ssh $K $H "powershell -NoProfile -Command \"New-Item -ItemType Directory -Force '$R/tools/blender/worldmap','$R/art/source/dem','$R/art/worldmap_sample/props' | Out-Null\""
scp $K /d/game/GrandStrategy/tools/blender/worldmap/*.py /d/game/GrandStrategy/tools/blender/worldmap/*.json $H:$R/tools/blender/worldmap/
scp $K /d/game/GrandStrategy/art/source/dem/etopo180_java_bali.csv $H:$R/art/source/dem/
