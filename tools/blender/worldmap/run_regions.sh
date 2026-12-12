#!/bin/sh
cd /d/game/GrandStrategy/tools/blender/worldmap
for v in "$@"; do PREP=1 sh go_world.sh $v 1 2>&1 | grep STATS; done
echo ALLDONE
