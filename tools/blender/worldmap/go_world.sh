#!/bin/sh
K="-i $HOME/.ssh/render_laptop -o BatchMode=yes -o ConnectTimeout=10"
H=ardial@DESKTOP-1RFBDIK
R="D:/game/GrandStrategy"
V=$1; S=${2:-1}
W=/d/game/GrandStrategy/tools/blender/worldmap
O=/d/game/GrandStrategy/art/worldmap_world
cd $W
[ -n "$PREP" ] && PYTHONIOENCODING=utf-8 python world_prep.py --view $V --out $R/art/worldmap_world/work
ssh $K $H "powershell -NoProfile -Command \"New-Item -ItemType Directory -Force '$R/tools/blender/worldmap','$R/art/worldmap_world/work' | Out-Null\""
scp -q $K $W/*.py $W/*.json $H:$R/tools/blender/worldmap/
scp -q $K $O/work/${V}_fields.npz $O/work/${V}_vec.json $H:$R/art/worldmap_world/work/
sh remote.sh world_render.py --base $R/tools/blender/worldmap/worldmap.json --world $R/tools/blender/worldmap/world.json --view $V --bundle $R/art/worldmap_world/work --out $R/art/worldmap_world --scale $S | grep -E "STATS|Error|Traceback|line|rror"
scp -q $K "$H:$R/art/worldmap_world/$V.png" $O/
