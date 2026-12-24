#!/bin/bash
# runk.sh bin seed years par names...
cd ~/work/eco; B=$1; SD=$2; Y=$3; P=$4; shift 4
for n in "$@"; do echo $n; done | KEEP=${KEEP-1} xargs -P $P -I{} dotnet $B/Lab.dll d/{} $SD $Y out/${T:-k}_{}_$SD ${EV:-10} >> out/runk.log 2>&1
