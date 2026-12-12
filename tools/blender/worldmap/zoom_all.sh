#!/bin/sh
cd /d/game/GrandStrategy/tools/blender/worldmap && sh sync.sh
DEM=D:/game/GrandStrategy/art/source/dem/etopo180_java_bali.csv
CFG=D:/game/GrandStrategy/tools/blender/worldmap/worldmap.json
OUT=D:/game/GrandStrategy/art/worldmap_sample
for L in Z1 Z2 Z3 Z4; do sh remote.sh zoom.py --config $CFG --dem $DEM --out $OUT --mode still --level $L 2>&1 | grep -E "^Z|Saved|Error"; done
for L in Z1 Z2 Z3 Z4; do sh remote.sh zoom.py --config $CFG --dem $DEM --out $OUT --mode frames --level $L 2>&1 | grep -E "Error|Traceback" ; echo frames $L done; done
sh remote.sh zoom.py --config $CFG --dem $DEM --out $OUT --mode encode 2>&1 | grep -E "Error|Traceback|Saved|Time"
echo ALLDONE
