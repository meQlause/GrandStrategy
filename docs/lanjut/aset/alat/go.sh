#!/bin/bash
# go.sh jobs.json scene.json...
cd ~/work/aset/build; [ -n "$NOB" ] || dotnet build -c Release -o out 2>&1 | grep -E "error" | sort -u | head
./out/forge /home/user/grandstrategy/unity/Assets/Resources/Map/Shapes ../$1 ../bin; shift
cd ..; for s in "$@"; do python3 shot.py $s 2>&1 | grep -iE "error|Trace|line " | head; done
