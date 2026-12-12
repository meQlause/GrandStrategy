#!/bin/sh
K="-i $HOME/.ssh/render_laptop -o BatchMode=yes -o ConnectTimeout=10"
H=ardial@192.168.1.4
R="D:/game/GrandStrategy"
W=/d/game/GrandStrategy
scp -q $K $W/tools/blender/worldmap/*.py $W/tools/blender/worldmap/worldmap.json $H:$R/tools/blender/worldmap/
