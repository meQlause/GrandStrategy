#!/bin/sh
cd /d/game/GrandStrategy/tools/blender/worldmap && sh sync.sh && sh remote.sh render.py --config D:/game/GrandStrategy/tools/blender/worldmap/worldmap.json --dem D:/game/GrandStrategy/art/source/dem/etopo180_java_bali.csv --shot $1 --out D:/game/GrandStrategy/art/worldmap_sample/$4 --scale $2 --state $3 | grep -v HIPEW
scp -q -i ~/.ssh/render_laptop -o BatchMode=yes "ardial@DESKTOP-1RFBDIK:D:/game/GrandStrategy/art/worldmap_sample/$4/$1_state_$3.png" /d/game/GrandStrategy/art/worldmap_sample/$4/
