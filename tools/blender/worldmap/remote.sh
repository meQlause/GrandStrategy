#!/bin/sh
K="-i $HOME/.ssh/render_laptop -o BatchMode=yes -o ConnectTimeout=10"
H=ardial@DESKTOP-1RFBDIK
R="D:/game/GrandStrategy"
S="$1"; shift
ssh $K $H "powershell -NoProfile -Command \"& 'C:/Program Files/Blender Foundation/Blender 5.2/blender.exe' -b --factory-startup -P '$R/tools/blender/worldmap/$S' -- $* 2>&1 | Select-Object -Last 40\""
